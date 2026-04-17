using System.ComponentModel.DataAnnotations;
using SysInv.Models;

namespace SysInv.ViewModels
{
    // ═══════════════════════════════════════════════════════════════════
    //  Category ViewModels
    // ═══════════════════════════════════════════════════════════════════
    public class CategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Descripción")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public int ProductCount { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  Supplier ViewModels
    // ═══════════════════════════════════════════════════════════════════
    public class SupplierViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido.")]
        [StringLength(150)]
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es requerido.")]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        [Display(Name = "Email de contacto")]
        public string ContactEmail { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Teléfono")]
        public string? Phone { get; set; }

        [Display(Name = "Dirección")]
        public string? Address { get; set; }

        [Display(Name = "Notas")]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  Product ViewModels
    // ═══════════════════════════════════════════════════════════════════
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido.")]
        [StringLength(200)]
        [Display(Name = "Nombre del producto")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El SKU es requerido.")]
        [StringLength(50)]
        [Display(Name = "SKU")]
        public string SKU { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "El precio es requerido.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        [Display(Name = "Precio")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "El stock mínimo es requerido.")]
        [Range(0, int.MaxValue)]
        [Display(Name = "Stock mínimo")]
        public int MinimumStock { get; set; }

        [Display(Name = "Imagen URL")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "La categoría es requerida.")]
        [Display(Name = "Categoría")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "El proveedor es requerido.")]
        [Display(Name = "Proveedor")]
        public int SupplierId { get; set; }

        // Para mostrar en la vista
        public string? CategoryName { get; set; }
        public string? SupplierName { get; set; }
        public int CurrentStock { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsLowStock { get; set; }
        public string? LastModifiedBy { get; set; }
    }

    public class ProductFilterViewModel
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public int? SupplierId { get; set; }
        public bool? IsActive { get; set; }
        public bool OnlyLowStock { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  Inventory ViewModels
    // ═══════════════════════════════════════════════════════════════════
    public class EntryViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un producto.")]
        [Display(Name = "Producto")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
        [Display(Name = "Cantidad")]
        public int Quantity { get; set; }

        [Display(Name = "Proveedor")]
        public int? SupplierId { get; set; }

        [Display(Name = "N° de documento / factura")]
        public string? DocumentNumber { get; set; }

        [Display(Name = "Motivo")]
        public string? Reason { get; set; }

        [Display(Name = "Fecha")]
        public DateTime MovementDate { get; set; } = DateTime.Now;
    }

    public class ExitViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un producto.")]
        [Display(Name = "Producto")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
        [Display(Name = "Cantidad")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "El motivo es requerido.")]
        [Display(Name = "Motivo")]
        public string Reason { get; set; } = string.Empty;

        [Display(Name = "Responsable")]
        public string? ResponsiblePerson { get; set; }

        [Display(Name = "Fecha")]
        public DateTime MovementDate { get; set; } = DateTime.Now;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  Dashboard ViewModel
    // ═══════════════════════════════════════════════════════════════════
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int LowStockProducts { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int TotalMovementsToday { get; set; }
        public int TotalCategories { get; set; }
        public int TotalSuppliers { get; set; }
        public IEnumerable<Product> LowStockItems { get; set; } = new List<Product>();
        public IEnumerable<InventoryMovement> RecentMovements { get; set; } = new List<InventoryMovement>();
    }

    // ═══════════════════════════════════════════════════════════════════
    //  Account ViewModels
    // ═══════════════════════════════════════════════════════════════════
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El email es requerido.")]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Recordarme")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El nombre completo es requerido.")]
        [StringLength(200)]
        [Display(Name = "Nombre completo")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es requerido.")]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Mínimo 8 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "El rol es requerido.")]
        [Display(Name = "Rol")]
        public string Role { get; set; } = "Consultor";
    }
}


