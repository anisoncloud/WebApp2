using WebApplication2.Dto;

namespace WebApplication2.IService
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> GetCategoryByIDAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto);
        Task<CategoryDto> UpdateCategoryAsync(int id, CategoryUpdateDto dto);
        Task DeleteCategoryAsync(int id);
        IQueryable<CategoryDto> GetAllCategories();
    }
}
