using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SysInv.Data;
using SysInv.Models;

namespace SysInv.Reports
{
    /// <summary>
    /// Implementación del servicio de reportes usando QuestPDF.
    /// QuestPDF es open-source (MIT) y no requiere licencia para proyectos académicos.
    ///
    /// Instalar: dotnet add package QuestPDF --version 2024.3.0
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        // Paleta de colores corporativos de SysInv
        private static readonly string ColorPrimary   = "#0d6efd";
        private static readonly string ColorDanger    = "#dc3545";
        private static readonly string ColorSuccess   = "#198754";
        private static readonly string ColorHeaderBg  = "#1a1d23";
        private static readonly string ColorRowAlt    = "#f8f9fa";
        private static readonly string ColorBorder    = "#dee2e6";

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
            // Configurar QuestPDF en modo Community (gratis)
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // ══════════════════════════════════════════════════════════════════
        //  Reporte de Inventario Actual
        // ══════════════════════════════════════════════════════════════════

        public async Task<byte[]> GenerateInventoryReportAsync(InventoryReportFilter filter)
        {
            // Obtener datos
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.IsActive)
                .AsQueryable();

            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId);

            if (filter.SupplierId.HasValue)
                query = query.Where(p => p.SupplierId == filter.SupplierId);

            if (filter.OnlyLowStock)
                query = query.Where(p => p.CurrentStock <= p.MinimumStock);

            var products = await query.OrderBy(p => p.Category!.Name).ThenBy(p => p.Name).ToListAsync();

            // Métricas del reporte
            int totalProducts   = products.Count;
            int totalUnits      = products.Sum(p => p.CurrentStock);
            decimal totalValue  = products.Sum(p => p.CurrentStock * p.Price);
            int lowStockCount   = products.Count(p => p.CurrentStock <= p.MinimumStock);

            // Generar PDF
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    // ── Encabezado de página ───────────────────────────────
                    page.Header().Element(ComposeHeader);

                    // ── Contenido ─────────────────────────────────────────
                    page.Content().Column(col =>
                    {
                        // Título del reporte
                        col.Item().PaddingBottom(8).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("REPORTE DE INVENTARIO")
                                    .FontSize(16).Bold().FontColor(ColorHeaderBg);
                                c.Item().Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                                    .FontSize(8).FontColor("#6c757d");
                            });

                            // Filtros aplicados
                            if (filter.CategoryId.HasValue || filter.SupplierId.HasValue || filter.OnlyLowStock)
                            {
                                row.RelativeItem().AlignRight().Column(c =>
                                {
                                    c.Item().Text("Filtros aplicados:").FontSize(8).Bold();
                                    if (!string.IsNullOrEmpty(filter.CategoryName))
                                        c.Item().Text($"Categoría: {filter.CategoryName}").FontSize(8);
                                    if (!string.IsNullOrEmpty(filter.SupplierName))
                                        c.Item().Text($"Proveedor: {filter.SupplierName}").FontSize(8);
                                    if (filter.OnlyLowStock)
                                        c.Item().Text("⚠ Solo productos con bajo stock").FontSize(8).FontColor(ColorDanger);
                                });
                            }
                        });

                        // ── Tarjetas de resumen ───────────────────────────
                        col.Item().PaddingBottom(12).Row(row =>
                        {
                            row.RelativeItem().Element(c => SummaryCard(c, "Total Productos", totalProducts.ToString(), ColorPrimary));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => SummaryCard(c, "Unidades en Stock", totalUnits.ToString("N0"), ColorSuccess));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => SummaryCard(c, "Valor Total", $"RD${totalValue:N2}", ColorHeaderBg));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => SummaryCard(c, "Bajo Stock Mínimo", lowStockCount.ToString(), ColorDanger));
                        });

                        // ── Tabla de productos ────────────────────────────
                        col.Item().Table(table =>
                        {
                            // Definir columnas
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(30);   // #
                                cols.ConstantColumn(75);   // SKU
                                cols.RelativeColumn(3);    // Nombre
                                cols.RelativeColumn(2);    // Categoría
                                cols.RelativeColumn(2);    // Proveedor
                                cols.ConstantColumn(65);   // Precio
                                cols.ConstantColumn(55);   // Stock actual
                                cols.ConstantColumn(55);   // Stock mín.
                                cols.ConstantColumn(80);   // Valor total
                                cols.ConstantColumn(60);   // Estado
                            });

                            // Encabezados
                            static IContainer HeaderCellStyle(IContainer c) =>
                                c.Background(ColorHeaderBg)
                                 .Padding(5)
                                 .DefaultTextStyle(x => x.FontColor(Colors.White).FontSize(8).Bold());

                            table.Header(h =>
                            {
                                h.Cell().Element(HeaderCellStyle).AlignCenter().Text("#");
                                h.Cell().Element(HeaderCellStyle).Text("SKU");
                                h.Cell().Element(HeaderCellStyle).Text("Producto");
                                h.Cell().Element(HeaderCellStyle).Text("Categoría");
                                h.Cell().Element(HeaderCellStyle).Text("Proveedor");
                                h.Cell().Element(HeaderCellStyle).AlignRight().Text("Precio");
                                h.Cell().Element(HeaderCellStyle).AlignCenter().Text("Stock");
                                h.Cell().Element(HeaderCellStyle).AlignCenter().Text("Mín.");
                                h.Cell().Element(HeaderCellStyle).AlignRight().Text("Valor Total");
                                h.Cell().Element(HeaderCellStyle).AlignCenter().Text("Estado");
                            });

                            // Filas de datos
                            int rowIndex = 0;
                            foreach (var p in products)
                            {
                                rowIndex++;
                                bool isLow = p.CurrentStock <= p.MinimumStock;
                                string rowBg = isLow ? "#fff3cd" : (rowIndex % 2 == 0 ? ColorRowAlt : Colors.White);

                                IContainer CellStyle(IContainer c) =>
                                    c.Background(rowBg).BorderBottom(1).BorderColor(ColorBorder).Padding(4);

                                table.Cell().Element(CellStyle).AlignCenter().Text(rowIndex.ToString()).FontColor("#6c757d");
                                table.Cell().Element(CellStyle).Text(p.SKU).FontFamily("Courier New").FontSize(8);
                                table.Cell().Element(CellStyle).Column(c =>
                                {
                                    c.Item().Text(p.Name).Bold();
                                    if (!string.IsNullOrEmpty(p.Description))
                                        c.Item().Text(p.Description.Length > 50
                                            ? p.Description[..50] + "..."
                                            : p.Description).FontSize(7).FontColor("#6c757d");
                                });
                                table.Cell().Element(CellStyle).Text(p.Category?.Name ?? "—");
                                table.Cell().Element(CellStyle).Text(p.Supplier?.Name ?? "—");
                                table.Cell().Element(CellStyle).AlignRight().Text($"RD${p.Price:N2}");
                                table.Cell().Element(CellStyle).AlignCenter()
                                    .Text(p.CurrentStock.ToString())
                                    .Bold()
                                    .FontColor(isLow ? ColorDanger : ColorSuccess);
                                table.Cell().Element(CellStyle).AlignCenter().Text(p.MinimumStock.ToString()).FontColor("#6c757d");
                                table.Cell().Element(CellStyle).AlignRight()
                                    .Text($"RD${(p.CurrentStock * p.Price):N2}").Bold();
                                table.Cell().Element(CellStyle).AlignCenter()
                                    .Text(isLow ? "⚠ Bajo" : "✓ OK")
                                    .FontColor(isLow ? ColorDanger : ColorSuccess);
                            }

                            // Fila de totales
                            IContainer TotalCellStyle(IContainer c) =>
                                c.Background(ColorHeaderBg).Padding(5)
                                 .DefaultTextStyle(x => x.FontColor(Colors.White).Bold().FontSize(9));

                            table.Cell().ColumnSpan(5).Element(TotalCellStyle).Text("TOTALES");
                            table.Cell().Element(TotalCellStyle).AlignCenter().Text(totalUnits.ToString("N0"));
                            table.Cell().Element(TotalCellStyle);
                            table.Cell().Element(TotalCellStyle).AlignRight().Text($"RD${totalValue:N2}");
                            table.Cell().Element(TotalCellStyle);
                        });
                    });

                    // ── Pie de página ──────────────────────────────────────
                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        // ══════════════════════════════════════════════════════════════════
        //  Reporte de Movimientos
        // ══════════════════════════════════════════════════════════════════

        public async Task<byte[]> GenerateMovementsReportAsync(DateTime from, DateTime to)
        {
            var movements = await _context.InventoryMovements
                .Include(m => m.Product).ThenInclude(p => p!.Category)
                .Include(m => m.User)
                .Where(m => m.MovementDate >= from && m.MovementDate <= to.AddDays(1) && !m.IsCancelled)
                .OrderByDescending(m => m.MovementDate)
                .ToListAsync();

            int totalEntries  = movements.Count(m => m.Type == MovementType.Entry);
            int totalExits    = movements.Count(m => m.Type == MovementType.Exit);
            int totalUnitsIn  = movements.Where(m => m.Type == MovementType.Entry).Sum(m => m.Quantity);
            int totalUnitsOut = movements.Where(m => m.Type == MovementType.Exit).Sum(m => m.Quantity);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Header().Element(ComposeHeader);

                    page.Content().Column(col =>
                    {
                        // Título
                        col.Item().PaddingBottom(8).Column(c =>
                        {
                            c.Item().Text("REPORTE DE MOVIMIENTOS DE INVENTARIO")
                                .FontSize(16).Bold().FontColor(ColorHeaderBg);
                            c.Item().Text($"Período: {from:dd/MM/yyyy} al {to:dd/MM/yyyy}  |  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                                .FontSize(8).FontColor("#6c757d");
                        });

                        // Resumen
                        col.Item().PaddingBottom(12).Row(row =>
                        {
                            row.RelativeItem().Element(c => SummaryCard(c, "Total Movimientos", movements.Count.ToString(), ColorPrimary));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => SummaryCard(c, "Entradas", $"{totalEntries} ({totalUnitsIn:N0} u.)", ColorSuccess));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => SummaryCard(c, "Salidas", $"{totalExits} ({totalUnitsOut:N0} u.)", ColorDanger));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => SummaryCard(c, "Balance Neto", $"+{totalUnitsIn - totalUnitsOut:N0} u.", ColorHeaderBg));
                        });

                        // Tabla
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(60);   // Fecha
                                cols.ConstantColumn(60);   // Tipo
                                cols.ConstantColumn(70);   // SKU
                                cols.RelativeColumn(3);    // Producto
                                cols.RelativeColumn(1.5f); // Categoría
                                cols.ConstantColumn(55);   // Cantidad
                                cols.ConstantColumn(55);   // Antes
                                cols.ConstantColumn(55);   // Después
                                cols.RelativeColumn(2);    // Motivo
                                cols.RelativeColumn(1.5f); // Usuario
                            });

                            static IContainer HCell(IContainer c) =>
                                c.Background(ColorHeaderBg).Padding(5)
                                 .DefaultTextStyle(x => x.FontColor(Colors.White).FontSize(8).Bold());

                            table.Header(h =>
                            {
                                h.Cell().Element(HCell).Text("Fecha");
                                h.Cell().Element(HCell).AlignCenter().Text("Tipo");
                                h.Cell().Element(HCell).Text("SKU");
                                h.Cell().Element(HCell).Text("Producto");
                                h.Cell().Element(HCell).Text("Categoría");
                                h.Cell().Element(HCell).AlignCenter().Text("Cant.");
                                h.Cell().Element(HCell).AlignCenter().Text("Antes");
                                h.Cell().Element(HCell).AlignCenter().Text("Después");
                                h.Cell().Element(HCell).Text("Motivo");
                                h.Cell().Element(HCell).Text("Usuario");
                            });

                            int rowIdx = 0;
                            foreach (var m in movements)
                            {
                                rowIdx++;
                                bool isEntry  = m.Type == MovementType.Entry;
                                string rowBg  = rowIdx % 2 == 0 ? ColorRowAlt : Colors.White;

                                IContainer Cell(IContainer c) =>
                                    c.Background(rowBg).BorderBottom(1).BorderColor(ColorBorder).Padding(4);

                                table.Cell().Element(Cell).Text(m.MovementDate.ToString("dd/MM/yy\nHH:mm")).FontSize(7.5f);
                                table.Cell().Element(Cell).AlignCenter()
                                    .Text(isEntry ? "▼ Entrada" : "▲ Salida")
                                    .FontColor(isEntry ? ColorSuccess : ColorDanger).Bold();
                                table.Cell().Element(Cell).Text(m.Product?.SKU ?? "—").FontFamily("Courier New").FontSize(8);
                                table.Cell().Element(Cell).Text(m.Product?.Name ?? "—");
                                table.Cell().Element(Cell).Text(m.Product?.Category?.Name ?? "—").FontSize(8);
                                table.Cell().Element(Cell).AlignCenter()
                                    .Text($"{(isEntry ? "+" : "-")}{m.Quantity}")
                                    .Bold().FontColor(isEntry ? ColorSuccess : ColorDanger);
                                table.Cell().Element(Cell).AlignCenter().Text(m.StockBefore.ToString()).FontColor("#6c757d");
                                table.Cell().Element(Cell).AlignCenter().Text(m.StockAfter.ToString()).Bold();
                                table.Cell().Element(Cell).Text(m.Reason ?? "—").FontSize(8);
                                table.Cell().Element(Cell).Text(m.User?.FullName ?? "Sistema").FontSize(7.5f);
                            }

                            if (!movements.Any())
                            {
                                table.Cell().ColumnSpan(10)
                                    .Padding(20).AlignCenter()
                                    .Text("No hay movimientos en el período seleccionado.")
                                    .FontColor("#6c757d").Italic();
                            }
                        });
                    });

                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        // ══════════════════════════════════════════════════════════════════
        //  Componentes reutilizables
        // ══════════════════════════════════════════════════════════════════

        private static void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("SysInv").FontSize(20).Bold().FontColor("#0d6efd");
                    c.Item().Text("Sistema de Gestión de Inventario").FontSize(9).FontColor("#6c757d");
                    c.Item().Text("ITLA · Programación III · 2025").FontSize(8).FontColor("#adb5bd");
                });
                row.ConstantItem(1).Background("#dee2e6");
                row.ConstantItem(10);
                row.AutoItem().AlignRight().AlignMiddle()
                    .Text("📦 INFORME OFICIAL").FontSize(10).Bold().FontColor("#1a1d23");
            });

            container.PaddingTop(5).LineHorizontal(2).LineColor("#0d6efd");
        }

        private static void ComposeFooter(IContainer container)
        {
            container.PaddingTop(4).Row(row =>
            {
                row.RelativeItem()
                    .Text("SysInv © 2025 · ITLA · Documento generado automáticamente")
                    .FontSize(7).FontColor("#adb5bd");
                row.AutoItem()
                    .Text(x =>
                    {
                        x.Span("Página ").FontSize(7).FontColor("#adb5bd");
                        x.CurrentPageNumber().FontSize(7).FontColor("#6c757d");
                        x.Span(" de ").FontSize(7).FontColor("#adb5bd");
                        x.TotalPages().FontSize(7).FontColor("#6c757d");
                    });
            });
        }

        private static void SummaryCard(IContainer container, string label, string value, string color)
        {
            container.Background(color).Padding(10).Column(c =>
            {
                c.Item().Text(value).FontSize(14).Bold().FontColor(Colors.White);
                c.Item().Text(label).FontSize(8).FontColor(Colors.White).Italic();
            });
        }
    }
}
