using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Dto
{
    public static class ProductDtoMapping
    {
        public static ProductDto ToProductDto(this Product product)
        {
            return new()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Categories = product.ProductCategories
                .Select(pc=>pc.Category
                .ToCategoryDto())
                .ToList() ?? new List<CategoryDto>()
            };
        }

        public static async Task<List<ProductDto>> ToProductDtoListAsync(this IQueryable<Product> query)
        {
            return await query.Select(product => new ProductDto
            {
                Id= product.Id,
                Name= product.Name,
                Categories = product.ProductCategories.Select(pc=>pc.Category.ToCategoryDto()).ToList()
            }).ToListAsync();
        }

        public static List<ProductDto> ToProductDtoList(this IEnumerable<Product> products)
        {
            return products.Select(p => p.ToProductDto()).ToList();
        }
        /*public static Product ToProduct(this ProductUpdateDto productUpdateDto)
        {
            return new()
            {
                Id = productUpdateDto.Id,
                Name=productUpdateDto.Name,
                ProductCategories=productUpdateDto.
            }
        }*/
        

    }
}

