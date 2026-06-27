using WebApplication2.Models;

namespace WebApplication2.Dto
{
    public static class CategoryDtoMapping
    {
        public static CategoryDto ToCategoryDto(this Category category)
        {
            return new()
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
            };
        }
    }
}
