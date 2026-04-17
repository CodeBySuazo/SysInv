using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SysInv.Reports;
using SysInv.Services.Interfaces;

namespace SysInv.Controllers
{
    /// <summary>
    /// Controlador para generación y descarga de reportes PDF.
    /// US-10: Reporte de inventario exportable en PDF.
    /// </summary>
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;
        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;

        public ReportsController(
            IReportService reportService,
            ICategoryService categoryService,
            ISupplierService supplierService)
        {
            _reportService = reportService;
            _categoryService = categoryService;
            _supplierService = supplierService;
        }

        // GET: /Reports
        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = new SelectList(await _categoryService.GetAllAsync(), "Id", "Name");
            ViewBag.Suppliers  = new SelectList(await _supplierService.GetAllAsync(),  "Id", "Name");
            return View();
        }

        // GET: /Reports/Inventory  →  descarga PDF inventario
        [HttpGet]
        public async Task<IActionResult> Inventory(
            int? categoryId, int? supplierId, bool onlyLowStock = false)
        {
            var categories = await _categoryService.GetAllAsync();
            var suppliers  = await _supplierService.GetAllAsync();

            var filter = new InventoryReportFilter
            {
                CategoryId   = categoryId,
                SupplierId   = supplierId,
                OnlyLowStock = onlyLowStock,
                CategoryName = categories.FirstOrDefault(c => c.Id == categoryId)?.Name,
                SupplierName = suppliers.FirstOrDefault(s => s.Id == supplierId)?.Name
            };

            var pdf = await _reportService.GenerateInventoryReportAsync(filter);

            var fileName = $"SysInv_Inventario_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
            return File(pdf, "application/pdf", fileName);
        }

        // GET: /Reports/Movements  →  descarga PDF movimientos
        [HttpGet]
        public async Task<IActionResult> Movements(DateTime? from, DateTime? to)
        {
            var dateFrom = from ?? DateTime.Today.AddDays(-30);
            var dateTo   = to   ?? DateTime.Today;

            var pdf = await _reportService.GenerateMovementsReportAsync(dateFrom, dateTo);

            var fileName = $"SysInv_Movimientos_{dateFrom:yyyyMMdd}_al_{dateTo:yyyyMMdd}.pdf";
            return File(pdf, "application/pdf", fileName);
        }
    }
}
