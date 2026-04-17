using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SysInv.Models
{
    public enum MovementType
    {
        Entry,  // Entrada (compra/recepción)
        Exit    // Salida (venta/consumo)
    }

    /// <summary>
    /// Movimiento de inventario (entrada o salida).
    /// Registra todo el historial de cambios de stock.
    /// Una entrada puede cancelarse dentro de las primeras 24 horas.
    /// </summary>
    public class InventoryMovement
    {
        public int Id { get; set; }

        [Required]
        public MovementType Type { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
        public int Quantity { get; set; }

        /// <summary>Stock del producto ANTES de este movimiento.</summary>
        public int StockBefore { get; set; }

        /// <summary>Stock del producto DESPUÉS de este movimiento.</summary>
        public int StockAfter { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        [StringLength(100)]
        public string? DocumentNumber { get; set; }  // Número de factura o documento

        [StringLength(200)]
        public string? ResponsiblePerson { get; set; }

        public bool IsCancelled { get; set; } = false;
        public DateTime MovementDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ¿Puede cancelarse? Solo dentro de las primeras 24 horas
        public bool CanBeCancelled =>
            !IsCancelled &&
            Type == MovementType.Entry &&
            (DateTime.UtcNow - CreatedAt).TotalHours <= 24;

        // Claves foráneas
        [Required]
        public int ProductId { get; set; }

        public string? UserId { get; set; }  // Quién registró el movimiento

        // Navegación
        public Product Product { get; set; } = null!;
        public ApplicationUser? User { get; set; }
    }
}
