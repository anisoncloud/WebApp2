using WebApplication2.Models;

namespace WebApplication2.Contract
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product> GetProductWithCategory(int productId);
        Task<Product> UpdateProductWithCateogry(int productId, Product product);
        IQueryable<Product> GetAllWithCategories();
        Task<Product?> GetByIDWithCategoriesAsync(int productId);
    }
}
