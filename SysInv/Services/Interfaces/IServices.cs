using SysInv.Models;
using SysInv.ViewModels;

namespace SysInv.Services.Interfaces
{
    // ═══════════════════════════════════════════════════════════════════
    //  ICategoryService
    // ═══════════════════════════════════════════════════════════════════
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync(bool includeInactive = false);
        Task<Category?> GetByIdAsync(int id);
        Task<Category> CreateAsync(CategoryViewModel model);
        Task<Category> UpdateAsync(int id, CategoryViewModel model);
        Task<bool> DeleteAsync(int id);              // Devuelve false si tiene productos
        Task<bool> ExistsNameAsync(string name, int? excludeId = null);
    }

    // ═══════════════════════════════════════════════════════════════════
    //  ISupplierService
    // ═══════════════════════════════════════════════════════════════════
    public interface ISupplierService
    {
        Task<IEnumerable<Supplier>> GetAllAsync(bool includeInactive = false);
        Task<Supplier?> GetByIdAsync(int id);
        Task<Supplier> CreateAsync(SupplierViewModel model);
        Task<Supplier> UpdateAsync(int id, SupplierViewModel model);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsEmailAsync(string email, int? excludeId = null);
    }

    // ═══════════════════════════════════════════════════════════════════
    //  IProductService
    // ═══════════════════════════════════════════════════════════════════
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync(ProductFilterViewModel? filter = null);
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(ProductViewModel model);
        Task<Product> UpdateAsync(int id, ProductViewModel model);
        Task<bool> DeactivateAsync(int id);          // Baja lógica
        Task<bool> DeleteAsync(int id);              // Eliminación física (sin movimientos)
        Task<bool> ExistsSkuAsync(string sku, int? excludeId = null);
        Task<IEnumerable<Product>> GetLowStockProductsAsync();
        Task<DashboardViewModel> GetDashboardMetricsAsync();
    }

    // ═══════════════════════════════════════════════════════════════════
    //  IInventoryService
    // ═══════════════════════════════════════════════════════════════════
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryMovement>> GetMovementsAsync(int? productId = null, DateTime? from = null, DateTime? to = null);
        Task<InventoryMovement?> GetMovementByIdAsync(int id);
        Task<InventoryMovement> RegisterEntryAsync(EntryViewModel model, string userId);
        Task<InventoryMovement> RegisterExitAsync(ExitViewModel model, string userId);
        Task<bool> CancelEntryAsync(int movementId);  // Solo dentro de 24h
    }
}
