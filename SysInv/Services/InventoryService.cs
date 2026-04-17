using Microsoft.EntityFrameworkCore;
using SysInv.Data;
using SysInv.Models;
using SysInv.Services.Interfaces;
using SysInv.ViewModels;

namespace SysInv.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ApplicationDbContext _context;

        public InventoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InventoryMovement>> GetMovementsAsync(
            int? productId = null, DateTime? from = null, DateTime? to = null)
        {
            var query = _context.InventoryMovements
                .Include(m => m.Product)
                    .ThenInclude(p => p.Category)
                .Include(m => m.User)
                .AsQueryable();

            if (productId.HasValue)
                query = query.Where(m => m.ProductId == productId);

            if (from.HasValue)
                query = query.Where(m => m.MovementDate >= from.Value);

            if (to.HasValue)
                query = query.Where(m => m.MovementDate <= to.Value.AddDays(1));

            return await query
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<InventoryMovement?> GetMovementByIdAsync(int id)
        {
            return await _context.InventoryMovements
                .Include(m => m.Product)
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<InventoryMovement> RegisterEntryAsync(EntryViewModel model, string userId)
        {
            // Obtener el producto con un lock optimista
            var product = await _context.Products.FindAsync(model.ProductId)
                ?? throw new KeyNotFoundException("Producto no encontrado.");

            if (!product.IsActive)
                throw new InvalidOperationException("No se puede registrar entrada a un producto inactivo.");

            int stockBefore = product.CurrentStock;
            int stockAfter = stockBefore + model.Quantity;

            // Actualizar stock
            product.CurrentStock = stockAfter;
            product.UpdatedAt = DateTime.UtcNow;

            var movement = new InventoryMovement
            {
                Type = MovementType.Entry,
                ProductId = model.ProductId,
                Quantity = model.Quantity,
                StockBefore = stockBefore,
                StockAfter = stockAfter,
                DocumentNumber = model.DocumentNumber?.Trim(),
                Reason = model.Reason?.Trim() ?? "Entrada de inventario",
                MovementDate = model.MovementDate,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.InventoryMovements.Add(movement);
            await _context.SaveChangesAsync();
            return movement;
        }

        public async Task<InventoryMovement> RegisterExitAsync(ExitViewModel model, string userId)
        {
            var product = await _context.Products.FindAsync(model.ProductId)
                ?? throw new KeyNotFoundException("Producto no encontrado.");

            if (!product.IsActive)
                throw new InvalidOperationException("No se puede registrar salida de un producto inactivo.");

            // Validar stock suficiente
            if (product.CurrentStock < model.Quantity)
                throw new InvalidOperationException(
                    $"Stock insuficiente. Disponible: {product.CurrentStock}, solicitado: {model.Quantity}.");

            int stockBefore = product.CurrentStock;
            int stockAfter = stockBefore - model.Quantity;

            product.CurrentStock = stockAfter;
            product.UpdatedAt = DateTime.UtcNow;

            var movement = new InventoryMovement
            {
                Type = MovementType.Exit,
                ProductId = model.ProductId,
                Quantity = model.Quantity,
                StockBefore = stockBefore,
                StockAfter = stockAfter,
                Reason = model.Reason.Trim(),
                ResponsiblePerson = model.ResponsiblePerson?.Trim(),
                MovementDate = model.MovementDate,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.InventoryMovements.Add(movement);
            await _context.SaveChangesAsync();
            return movement;
        }

        public async Task<bool> CancelEntryAsync(int movementId)
        {
            var movement = await _context.InventoryMovements
                .Include(m => m.Product)
                .FirstOrDefaultAsync(m => m.Id == movementId);

            if (movement == null) return false;

            // Solo entradas, no canceladas, dentro de las primeras 24h
            if (!movement.CanBeCancelled)
                throw new InvalidOperationException(
                    "Esta entrada no puede cancelarse. Solo se permite dentro de las primeras 24 horas.");

            // Revertir el stock
            movement.Product.CurrentStock -= movement.Quantity;
            movement.Product.UpdatedAt = DateTime.UtcNow;
            movement.IsCancelled = true;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
