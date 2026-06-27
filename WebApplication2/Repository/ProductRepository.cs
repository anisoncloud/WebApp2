using Microsoft.EntityFrameworkCore;
using WebApplication2.Contract;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public IQueryable<Product> GetAllWithCategories()
        {
            return _dbSet
                .Include(p => p.ProductCategories)
                .ThenInclude(pc => pc.Category)
                .OrderByDescending(p => p.Id)
                .AsNoTracking();
        }

        public Task<Product?> GetByIDWithCategoriesAsync(int productId)
        {
            return _dbSet
                .Include(p => p.ProductCategories)
                .ThenInclude(pc => pc.Category)
                .FirstOrDefaultAsync(x => x.Id == productId);
        }

        public async Task<Product> GetProductWithCategory(int productId)
        {
            var product = await _dbSet
                 .Include(x => x.ProductCategories)
                 .ThenInclude(x=>x.Category)
                 .FirstOrDefaultAsync(x=>x.Id == productId);        
            return product;
        }
        public async Task<Product> UpdateProductWithCateogry(int productId, Product product)
        {
            var productToUpdate = await _dbSet
                 .Include(x => x.ProductCategories)
                 .ThenInclude(x => x.Category)
                 .FirstOrDefaultAsync(x => x.Id == productId);
            productToUpdate.Name = product.Name;
            productToUpdate.Description = product.Description;
            productToUpdate.ProductCategories.Clear();
            foreach (var item in product.ProductCategories.Distinct())
            {
                productToUpdate.ProductCategories.Add(new ProductCategory 
                {   CategoryId = item.CategoryId,
                    ProductId = item.ProductId,
                });
            }            
            return productToUpdate;
        }
    }
}
