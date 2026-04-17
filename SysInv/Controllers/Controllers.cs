// ═══════════════════════════════════════════════════════════════════════
//  CONTROLLERS - SysInv
//  Archivo: Controllers/AllControllers.cs
//  Divide en archivos separados si prefieres: uno por controlador.
// ═══════════════════════════════════════════════════════════════════════

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SysInv.Models;
using SysInv.Services.Interfaces;
using SysInv.ViewModels;

namespace SysInv.Controllers
{
    // ═══════════════════════════════════════════════════════════════════
    //  DashboardController  (pantalla de inicio con métricas)
    // ═══════════════════════════════════════════════════════════════════
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IProductService _productService;

        public DashboardController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var metrics = await _productService.GetDashboardMetricsAsync();
            return View(metrics);
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  CategoriesController
    // ═══════════════════════════════════════════════════════════════════
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: /Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync(includeInactive: true);
            return View(categories);
        }

        // GET: /Categories/Create
        [Authorize(Roles = "Administrador")]
        public IActionResult Create() => View(new CategoryViewModel());

        // POST: /Categories/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _categoryService.ExistsNameAsync(model.Name))
            {
                ModelState.AddModelError("Name", "Ya existe una categoría con ese nombre.");
                return View(model);
            }

            await _categoryService.CreateAsync(model);
            TempData["Success"] = "Categoría creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categories/Edit/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var cat = await _categoryService.GetByIdAsync(id);
            if (cat == null) return NotFound();

            return View(new CategoryViewModel
            {
                Id = cat.Id,
                Name = cat.Name,
                Description = cat.Description,
                IsActive = cat.IsActive,
                ProductCount = cat.ProductCount
            });
        }

        // POST: /Categories/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id, CategoryViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _categoryService.ExistsNameAsync(model.Name, id))
            {
                ModelState.AddModelError("Name", "Ya existe otra categoría con ese nombre.");
                return View(model);
            }

            await _categoryService.UpdateAsync(id, model);
            TempData["Success"] = "Categoría actualizada.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Categories/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _categoryService.DeleteAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Categoría eliminada."
                : "No se puede eliminar: la categoría tiene productos activos.";

            return RedirectToAction(nameof(Index));
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  SuppliersController
    // ═══════════════════════════════════════════════════════════════════
    [Authorize]
    public class SuppliersController : Controller
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        public async Task<IActionResult> Index()
        {
            var suppliers = await _supplierService.GetAllAsync(includeInactive: true);
            return View(suppliers);
        }

        [Authorize(Roles = "Administrador")]
        public IActionResult Create() => View(new SupplierViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(SupplierViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _supplierService.ExistsEmailAsync(model.ContactEmail))
            {
                ModelState.AddModelError("ContactEmail", "Ya existe un proveedor con ese email.");
                return View(model);
            }

            await _supplierService.CreateAsync(model);
            TempData["Success"] = "Proveedor creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _supplierService.GetByIdAsync(id);
            if (supplier == null) return NotFound();

            return View(new SupplierViewModel
            {
                Id = supplier.Id,
                Name = supplier.Name,
                ContactEmail = supplier.ContactEmail,
                Phone = supplier.Phone,
                Address = supplier.Address,
                Notes = supplier.Notes,
                IsActive = supplier.IsActive
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id, SupplierViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _supplierService.ExistsEmailAsync(model.ContactEmail, id))
            {
                ModelState.AddModelError("ContactEmail", "Otro proveedor ya tiene ese email.");
                return View(model);
            }

            await _supplierService.UpdateAsync(id, model);
            TempData["Success"] = "Proveedor actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _supplierService.DeleteAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Proveedor eliminado."
                : "No se puede eliminar: el proveedor tiene productos asociados.";

            return RedirectToAction(nameof(Index));
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  ProductsController
    // ═══════════════════════════════════════════════════════════════════
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductsController(
            IProductService productService,
            ICategoryService categoryService,
            ISupplierService supplierService,
            UserManager<ApplicationUser> userManager)
        {
            _productService = productService;
            _categoryService = categoryService;
            _supplierService = supplierService;
            _userManager = userManager;
        }

        // GET: /Products
        public async Task<IActionResult> Index(ProductFilterViewModel? filter)
        {
            filter ??= new ProductFilterViewModel();
            var products = await _productService.GetAllAsync(filter);

            // Poblar listas para los filtros en la vista
            ViewBag.Categories = new SelectList(
                await _categoryService.GetAllAsync(), "Id", "Name", filter.CategoryId);
            ViewBag.Suppliers = new SelectList(
                await _supplierService.GetAllAsync(), "Id", "Name", filter.SupplierId);
            ViewBag.Filter = filter;

            return View(products);
        }

        // GET: /Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            return product == null ? NotFound() : View(product);
        }

        // GET: /Products/Create
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new ProductViewModel());
        }

        // POST: /Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(model);
            }

            if (await _productService.ExistsSkuAsync(model.SKU))
            {
                ModelState.AddModelError("SKU", "Ya existe un producto con ese SKU.");
                await PopulateDropdownsAsync();
                return View(model);
            }

            var product = await _productService.CreateAsync(model);
            TempData["Success"] = $"Producto '{product.Name}' creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Edit/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            await PopulateDropdownsAsync();
            return View(new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Description = product.Description,
                Price = product.Price,
                MinimumStock = product.MinimumStock,
                CurrentStock = product.CurrentStock,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                SupplierId = product.SupplierId,
                IsActive = product.IsActive
            });
        }

        // POST: /Products/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id, ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(model);
            }

            model.LastModifiedBy = _userManager.GetUserName(User);
            await _productService.UpdateAsync(id, model);
            TempData["Success"] = "Producto actualizado.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Products/Deactivate/5  (baja lógica)
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Deactivate(int id)
        {
            await _productService.DeactivateAsync(id);
            TempData["Success"] = "Producto desactivado.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Products/Delete/5  (eliminación física - solo sin movimientos)
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Producto eliminado."
                : "No se puede eliminar: el producto tiene historial de movimientos.";

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync()
        {
            ViewBag.Categories = new SelectList(await _categoryService.GetAllAsync(), "Id", "Name");
            ViewBag.Suppliers = new SelectList(await _supplierService.GetAllAsync(), "Id", "Name");
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  InventoryController
    // ═══════════════════════════════════════════════════════════════════
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly IInventoryService _inventoryService;
        private readonly IProductService _productService;
        private readonly UserManager<ApplicationUser> _userManager;

        public InventoryController(
            IInventoryService inventoryService,
            IProductService productService,
            UserManager<ApplicationUser> userManager)
        {
            _inventoryService = inventoryService;
            _productService = productService;
            _userManager = userManager;
        }

        // GET: /Inventory  (historial de movimientos)
        public async Task<IActionResult> Index(int? productId, DateTime? from, DateTime? to)
        {
            var movements = await _inventoryService.GetMovementsAsync(productId, from, to);
            ViewBag.ProductId = productId;
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            return View(movements);
        }

        // GET: /Inventory/Entry
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Entry()
        {
            await PopulateProductsAsync();
            return View(new EntryViewModel { MovementDate = DateTime.Now });
        }

        // POST: /Inventory/Entry
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Entry(EntryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProductsAsync();
                return View(model);
            }

            try
            {
                var userId = _userManager.GetUserId(User)!;
                var movement = await _inventoryService.RegisterEntryAsync(model, userId);
                TempData["Success"] = $"Entrada registrada: +{movement.Quantity} unidades. Stock actual: {movement.StockAfter}.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                await PopulateProductsAsync();
                return View(model);
            }
        }

        // GET: /Inventory/Exit
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Exit()
        {
            await PopulateProductsAsync();
            return View(new ExitViewModel { MovementDate = DateTime.Now });
        }

        // POST: /Inventory/Exit
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Exit(ExitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProductsAsync();
                return View(model);
            }

            try
            {
                var userId = _userManager.GetUserId(User)!;
                var movement = await _inventoryService.RegisterExitAsync(model, userId);

                string msg = $"Salida registrada: -{movement.Quantity} unidades. Stock actual: {movement.StockAfter}.";
                if (movement.StockAfter <= movement.Product?.MinimumStock)
                    msg += " ⚠️ ALERTA: El producto está bajo el stock mínimo.";

                TempData["Success"] = msg;
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Quantity", ex.Message);
                await PopulateProductsAsync();
                return View(model);
            }
        }

        // POST: /Inventory/Cancel/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _inventoryService.CancelEntryAsync(id);
                TempData["Success"] = "Entrada cancelada y stock revertido.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateProductsAsync()
        {
            var products = await _productService.GetAllAsync();
            ViewBag.Products = new SelectList(
                products.Select(p => new { p.Id, Display = $"{p.SKU} - {p.Name} (Stock: {p.CurrentStock})" }),
                "Id", "Display");
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  AccountController  (Login, Logout, Register)
    // ═══════════════════════════════════════════════════════════════════
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Account/Login
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
                return LocalRedirect(returnUrl ?? "/Dashboard");

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Cuenta bloqueada por 15 minutos por múltiples intentos fallidos.");
                return View(model);
            }

            ModelState.AddModelError("", "Email o contraseña incorrectos.");
            return View(model);
        }

        // GET: /Account/Register  (solo admins pueden registrar usuarios)
        [Authorize(Roles = "Administrador")]
        public IActionResult Register() => View(new RegisterViewModel());

        // POST: /Account/Register
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);
                TempData["Success"] = $"Usuario '{model.FullName}' registrado con rol {model.Role}.";
                return RedirectToAction("Index", "Dashboard");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}

