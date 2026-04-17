using System.ComponentModel.DataAnnotations;

namespace SysInv.Models
{
    /// <summary>
    /// Categoría de productos. Una categoría puede tener múltiples productos.
    /// No se puede eliminar si tiene productos asociados.
    /// </summary>
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es requerido.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public ICollection<Product> Products { get; set; } = new List<Product>();

        // Propiedad calculada (no mapeada a BD)
        public int ProductCount => Products?.Count ?? 0;
    }
}
