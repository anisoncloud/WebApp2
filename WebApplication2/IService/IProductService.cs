using WebApplication2.Dto;

namespace WebApplication2.IService
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(ProductCreateDto dto);
        Task<ProductDto> GetProductWithCategoryAsync(int id);
        Task<bool> UpdateProductAsync(int id, ProductUpdateDto dto);
        Task<ProductDto?> GetProductForEditAsync(int id); 

    }
}
