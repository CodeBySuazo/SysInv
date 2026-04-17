using Microsoft.EntityFrameworkCore;
using SysInv.Data;
using SysInv.Models;
using SysInv.Services.Interfaces;
using SysInv.ViewModels;

namespace SysInv.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(ProductFilterViewModel? filter = null)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .AsQueryable();

            if (filter != null)
            {
                // Filtro por texto (nombre, SKU o descripción)
                if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
                {
                    var term = filter.SearchTerm.ToLower().Trim();
                    query = query.Where(p =>
                        p.Name.ToLower().Contains(term) ||
                        p.SKU.ToLower().Contains(term) ||
                        (p.Description != null && p.Description.ToLower().Contains(term)));
                }

                if (filter.CategoryId.HasValue)
                    query = query.Where(p => p.CategoryId == filter.CategoryId);

                if (filter.SupplierId.HasValue)
                    query = query.Where(p => p.SupplierId == filter.SupplierId);

                if (filter.IsActive.HasValue)
                    query = query.Where(p => p.IsActive == filter.IsActive);

                if (filter.OnlyLowStock)
                    query = query.Where(p => p.CurrentStock <= p.MinimumStock);
            }
            else
            {
                // Por defecto solo activos
                query = query.Where(p => p.IsActive);
            }

            // Paginación
            int page = filter?.Page ?? 1;
            int pageSize = filter?.PageSize ?? 20;
            query = query.Skip((page - 1) * pageSize).Take(pageSize);

            return await query.OrderBy(p => p.Name).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Movements.OrderByDescending(m => m.CreatedAt).Take(10))
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product> CreateAsync(ProductViewModel model)
        {
            var product = new Product
            {
                Name = model.Name.Trim(),
                SKU = model.SKU.Trim().ToUpper(),
                Description = model.Description?.Trim(),
                Price = model.Price,
                MinimumStock = model.MinimumStock,
                CurrentStock = 0,      // Empieza en 0; se actualiza con movimientos
                ImageUrl = model.ImageUrl,
                CategoryId = model.CategoryId,
                SupplierId = model.SupplierId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> UpdateAsync(int id, ProductViewModel model)
        {
            var product = await _context.Products.FindAsync(id)
                ?? throw new KeyNotFoundException($"Producto con ID {id} no encontrado.");

            // El SKU no se modifica (regla de negocio)
            product.Name = model.Name.Trim();
            product.Description = model.Description?.Trim();
            product.Price = model.Price;
            product.MinimumStock = model.MinimumStock;
            product.ImageUrl = model.ImageUrl;
            product.CategoryId = model.CategoryId;
            product.SupplierId = model.SupplierId;
            product.UpdatedAt = DateTime.UtcNow;
            product.LastModifiedBy = model.Name; // En el controlador se pasa el usuario actual

            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Movements)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return false;

            // No eliminar si tiene historial de movimientos
            if (product.Movements.Any()) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsSkuAsync(string sku, int? excludeId = null)
        {
            return await _context.Products.AnyAsync(p =>
                p.SKU.ToUpper() == sku.ToUpper().Trim() &&
                (excludeId == null || p.Id != excludeId));
        }

        public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.IsActive && p.CurrentStock <= p.MinimumStock)
                .OrderBy(p => p.CurrentStock)
                .ToListAsync();
        }

        public async Task<DashboardViewModel> GetDashboardMetricsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.IsActive)
                .ToListAsync();

            var lowStockItems = products
                .Where(p => p.CurrentStock <= p.MinimumStock)
                .OrderBy(p => p.CurrentStock)
                .ToList();

            var recentMovements = await _context.InventoryMovements
                .Include(m => m.Product)
                .Include(m => m.User)
                .OrderByDescending(m => m.CreatedAt)
                .Take(10)
                .ToListAsync();

            var today = DateTime.UtcNow.Date;
            var movementsToday = await _context.InventoryMovements
                .CountAsync(m => m.CreatedAt.Date == today);

            return new DashboardViewModel
            {
                TotalProducts = products.Count,
                LowStockProducts = lowStockItems.Count,
                TotalInventoryValue = products.Sum(p => (decimal)p.CurrentStock * p.Price),
                TotalMovementsToday = movementsToday,
                TotalCategories = await _context.Categories.CountAsync(c => c.IsActive),
                TotalSuppliers = await _context.Suppliers.CountAsync(s => s.IsActive),
                LowStockItems = lowStockItems,
                RecentMovements = recentMovements
            };
        }
    }
}
