namespace SysInv.Reports
{
    /// <summary>
    /// Servicio de generación de reportes PDF.
    /// Usa QuestPDF (open-source, fluent API, sin licencia para uso académico).
    /// </summary>
    public interface IReportService
    {
        /// <summary>Genera el reporte de inventario actual en PDF.</summary>
        Task<byte[]> GenerateInventoryReportAsync(InventoryReportFilter filter);

        /// <summary>Genera el reporte de movimientos en PDF.</summary>
        Task<byte[]> GenerateMovementsReportAsync(DateTime from, DateTime to);
    }

    public class InventoryReportFilter
    {
        public int? CategoryId { get; set; }
        public int? SupplierId { get; set; }
        public bool OnlyLowStock { get; set; }
        public string? CategoryName { get; set; }
        public string? SupplierName { get; set; }
    }
}
