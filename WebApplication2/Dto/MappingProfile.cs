using AutoMapper;
using WebApplication2.Models;

namespace WebApplication2.Dto
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            
            CreateMap<CategoryCreateDto, Category>()
                .ForMember(x => x.ProductCategories, o => o.Ignore());
            CreateMap<Category, CategoryDto>();
            /*CreateMap<Category, CategoryDto>()
                .ForMember(x => x.CreatedAt, o => o.MapFrom(p => p.CreatedAt))
                .ForMember(x => x.UpdatedAt, o => o.MapFrom(p => p.UpdatedAt));*/
            CreateMap<Product, ProductDto>()
                .ForMember(x=>x.Categories, o=>o.MapFrom(y=>y.ProductCategories.Select(m=>m.Category)));
            CreateMap<ProductCreateDto, Product>();
        }
    }
}
