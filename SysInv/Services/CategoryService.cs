using Microsoft.EntityFrameworkCore;
using SysInv.Data;
using SysInv.Models;
using SysInv.Services.Interfaces;
using SysInv.ViewModels;

namespace SysInv.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.Categories
                .Include(c => c.Products)
                .AsQueryable();

            if (!includeInactive)
                query = query.Where(c => c.IsActive);

            return await query.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Category> CreateAsync(CategoryViewModel model)
        {
            var category = new Category
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category> UpdateAsync(int id, CategoryViewModel model)
        {
            var category = await _context.Categories.FindAsync(id)
                ?? throw new KeyNotFoundException($"Categoría con ID {id} no encontrada.");

            category.Name = model.Name.Trim();
            category.Description = model.Description?.Trim();
            category.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return false;

            // Regla de negocio: no eliminar si tiene productos activos
            if (category.Products.Any(p => p.IsActive))
                return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsNameAsync(string name, int? excludeId = null)
        {
            return await _context.Categories.AnyAsync(c =>
                c.Name.ToLower() == name.ToLower().Trim() &&
                (excludeId == null || c.Id != excludeId));
        }
    }
}
