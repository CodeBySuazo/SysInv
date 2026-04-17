using Microsoft.EntityFrameworkCore;
using SysInv.Data;
using SysInv.Models;
using SysInv.Services.Interfaces;
using SysInv.ViewModels;

namespace SysInv.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;

        public SupplierService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.Suppliers.AsQueryable();

            if (!includeInactive)
                query = query.Where(s => s.IsActive);

            return await query.OrderBy(s => s.Name).ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Supplier> CreateAsync(SupplierViewModel model)
        {
            var supplier = new Supplier
            {
                Name = model.Name.Trim(),
                ContactEmail = model.ContactEmail.Trim().ToLower(),
                Phone = model.Phone?.Trim(),
                Address = model.Address?.Trim(),
                Notes = model.Notes?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }

        public async Task<Supplier> UpdateAsync(int id, SupplierViewModel model)
        {
            var supplier = await _context.Suppliers.FindAsync(id)
                ?? throw new KeyNotFoundException($"Proveedor con ID {id} no encontrado.");

            supplier.Name = model.Name.Trim();
            supplier.ContactEmail = model.ContactEmail.Trim().ToLower();
            supplier.Phone = model.Phone?.Trim();
            supplier.Address = model.Address?.Trim();
            supplier.Notes = model.Notes?.Trim();
            supplier.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
            return supplier;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null) return false;

            if (supplier.Products.Any())
                return false; // No eliminar si tiene productos asociados

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsEmailAsync(string email, int? excludeId = null)
        {
            return await _context.Suppliers.AnyAsync(s =>
                s.ContactEmail.ToLower() == email.ToLower().Trim() &&
                (excludeId == null || s.Id != excludeId));
        }
    }
}
