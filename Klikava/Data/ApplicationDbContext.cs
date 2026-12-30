using Klikava.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Klikava.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Currency> Currencies { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(e =>
            {
                e.Property(u => u.FirstName).HasMaxLength(100);
                e.Property(u => u.LastName).HasMaxLength(100);
                e.Property(u => u.Country).HasMaxLength(100);
                e.Property(u => u.City).HasMaxLength(100);
                e.Property(u => u.Address).HasMaxLength(300);
            });

            builder.Entity<Category>(e =>
            {
                e.Property(c => c.Name).HasMaxLength(100).IsRequired();

                e.HasOne(c => c.ParentCategory)
                 .WithMany(c => c.Children)
                 .HasForeignKey(c => c.ParentCategoryId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Product>(e =>
            {
                e.Property(p => p.Name).HasMaxLength(200).IsRequired();
                e.Property(p => p.Sku).HasMaxLength(50).IsRequired();
                e.HasIndex(p => p.Sku).IsUnique();

                e.Property(p => p.Price).HasPrecision(18, 2);
                e.Property(p => p.OldPrice).HasPrecision(18, 2);
                e.Property(p => p.Tags).HasMaxLength(500);

                e.HasOne(p => p.Category)
                 .WithMany(c => c.Products)
                 .HasForeignKey(p => p.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.Seller)
                 .WithMany(u => u.Products)
                 .HasForeignKey(p => p.SellerId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Currency>(e =>
            {
                e.Property(c => c.Code).HasMaxLength(3).IsRequired();
                e.HasIndex(c => c.Code).IsUnique();
                e.Property(c => c.Rate).HasPrecision(18, 4);
            });
        }
    }
}
