using Microsoft.EntityFrameworkCore;
using EF_JWTImplementation.Models;

namespace EF_JWTImplementation.DataAccessLayer
{
    public class appDbContext : DbContext
    {
        public appDbContext(DbContextOptions<appDbContext> options) : base(options) { }

        public DbSet<User> users { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Role> roles { get; set; }
        public DbSet<UserRole> userRoles { get; set; }
        public DbSet<ProductAuditLog> productAuditLogs { get; set; }
        public DbSet<RefreshToken> refreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── UserRole: composite primary key (UserId + RoleId) ──────────────────
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Role: unique name ───────────────────────────────────────────────────
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Name)
                .IsUnique();

            // ── Category: unique name ───────────────────────────────────────────────
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            // ── Product: FK to Category, decimal precision ──────────────────────────
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);  // deleting a category nulls the FK, not the product

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // ── ProductAuditLog: no cascade delete from User (logs must survive) ────
            modelBuilder.Entity<ProductAuditLog>()
                .HasOne(a => a.PerformedBy)
                .WithMany()
                .HasForeignKey(a => a.PerformedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── RefreshToken: cascade delete when user is deleted ───────────────────
            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Seed default roles ──────────────────────────────────────────────────
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin",   Description = "Full system access" },
                new Role { Id = 2, Name = "User",    Description = "Standard read/write access" },
                new Role { Id = 3, Name = "Manager", Description = "Product and category management" }
            );

            // ── Seed default categories ─────────────────────────────────────────────
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics",  Description = "Electronic devices and accessories" },
                new Category { Id = 2, Name = "Clothing",     Description = "Apparel and fashion items" },
                new Category { Id = 3, Name = "Food",         Description = "Edible products and groceries" },
                new Category { Id = 4, Name = "Furniture",    Description = "Home and office furniture" },
                new Category { Id = 5, Name = "Uncategorized",Description = "Default category" }
            );
        }
    }
}
