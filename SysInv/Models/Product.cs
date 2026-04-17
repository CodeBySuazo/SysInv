using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SysInv.Models
{
    /// <summary>
    /// Producto del inventario.
    /// Soporta baja lógica (IsActive = false) en lugar de eliminación física.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es requerido.")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El SKU es requerido.")]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "El precio es requerido.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int CurrentStock { get; set; } = 0;

        [Required(ErrorMessage = "El stock mínimo es requerido.")]
        [Range(0, int.MaxValue)]
        public int MinimumStock { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Auditoría
        public string? LastModifiedBy { get; set; }

        // Claves foráneas
        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        // Navegación
        public Category Category { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
        public ICollection<InventoryMovement> Movements { get; set; } = new List<InventoryMovement>();

        // Propiedad calculada: ¿está bajo el stock mínimo?
        public bool IsLowStock => CurrentStock <= MinimumStock;

        // Valor total del stock
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue => CurrentStock * Price;
    }
}
