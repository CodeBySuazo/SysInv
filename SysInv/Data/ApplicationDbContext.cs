using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SysInv.Models;

namespace SysInv.Data
{
    /// <summary>
    /// Contexto principal de Entity Framework Core.
    /// Hereda de IdentityDbContext para integrar ASP.NET Core Identity.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ── DbSets ──────────────────────────────────────────────────────────
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<InventoryMovement> InventoryMovements { get; set; }

        // ── Configuración del modelo ────────────────────────────────────────
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ── Category ────────────────────────────────────────────────────
            builder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.Name).IsUnique();
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            });

            // ── Supplier ────────────────────────────────────────────────────
            builder.Entity<Supplier>(entity =>
            {
                entity.HasIndex(s => s.ContactEmail).IsUnique();
                entity.Property(s => s.Name).IsRequired().HasMaxLength(150);
            });

            // ── Product ─────────────────────────────────────────────────────
            builder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.SKU).IsUnique();

                entity.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");

                // Relación Producto → Categoría (un producto tiene una categoría)
                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);  // No eliminar categorías con productos

                // Relación Producto → Proveedor
                entity.HasOne(p => p.Supplier)
                    .WithMany(s => s.Products)
                    .HasForeignKey(p => p.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);

                // TotalValue es calculado, no se guarda en BD
                entity.Ignore(p => p.TotalValue);
                entity.Ignore(p => p.IsLowStock);
            });

            // ── InventoryMovement ────────────────────────────────────────────
            builder.Entity<InventoryMovement>(entity =>
            {
                entity.HasOne(m => m.Product)
                    .WithMany(p => p.Movements)
                    .HasForeignKey(m => m.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(m => m.User)
                    .WithMany(u => u.InventoryMovements)
                    .HasForeignKey(m => m.UserId)
                    .OnDelete(DeleteBehavior.SetNull);

                // CanBeCancelled es calculado, no se guarda en BD
                entity.Ignore(m => m.CanBeCancelled);
            });

            // ── Seed Data ────────────────────────────────────────────────────
            SeedData(builder);
        }

        private static void SeedData(ModelBuilder builder)
        {
            // Categorías iniciales
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electrónica", Description = "Dispositivos electrónicos y accesorios", CreatedAt = new DateTime(2025, 1, 1) },
                new Category { Id = 2, Name = "Oficina", Description = "Artículos de papelería y oficina", CreatedAt = new DateTime(2025, 1, 1) },
                new Category { Id = 3, Name = "Limpieza", Description = "Productos de limpieza e higiene", CreatedAt = new DateTime(2025, 1, 1) }
            );

            // Proveedor inicial de ejemplo
            builder.Entity<Supplier>().HasData(
                new Supplier
                {
                    Id = 1,
                    Name = "TechSupply RD",
                    ContactEmail = "ventas@techsupply.com.do",
                    Phone = "809-000-0001",
                    Address = "Santo Domingo, RD",
                    CreatedAt = new DateTime(2025, 1, 1)
                }
            );
        }
    }
}
