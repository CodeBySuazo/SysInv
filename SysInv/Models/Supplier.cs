using System.ComponentModel.DataAnnotations;

namespace SysInv.Models
{
    /// <summary>
    /// Proveedor de productos. Contiene información de contacto.
    /// </summary>
    public class Supplier
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del proveedor es requerido.")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email de contacto es requerido.")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido.")]
        [StringLength(200)]
        public string ContactEmail { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Ingrese un teléfono válido.")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
