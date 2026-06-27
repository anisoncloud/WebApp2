using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ProductCategory>()
                .HasKey(pc=>new {pc.CategoryId,pc.ProductId});
            modelBuilder.Entity<Product>()
                .HasMany(p => p.ProductCategories)
                .WithOne(p => p.Product)
                .HasForeignKey(p => p.ProductId);
            modelBuilder.Entity<Category>()
                .HasMany(c => c.ProductCategories)
                .WithOne(c => c.Category)
                .HasForeignKey(c => c.CategoryId);
        }
        
    }
}
