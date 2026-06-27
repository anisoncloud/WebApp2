using AutoMapper;
using WebApplication2.Dto;
using WebApplication2.IService;
using WebApplication2.Models;

namespace WebApplication2.Service
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public ProductService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<ProductDto> CreateProductAsync(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
            };
            foreach (var catId in dto.CategoryIds.Distinct())
            {
                product.ProductCategories.Add(new ProductCategory { CategoryId = catId });
            }
            await _uow.Products.AddAsync(product);
            await _uow.CommitAsync();
            return _mapper.Map<ProductDto>(product);
        }

        

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            /*var products = await _uow.Products.GetAllFromDbAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);*/
            var products = _uow.Products.GetAllFromDb();
            return await products.ToProductDtoListAsync();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _uow.Products.GetByIdAsync(id);
            return _mapper.Map<ProductDto>(product);
        }

        internal ProductDto CategoryMappingWithProductAsync(Product product)
        {
            var dto = _mapper.Map<ProductDto>(product);
            dto.Categories = product.ProductCategories
                .Where(pc=>pc.Category != null)
                .Select(pc=> new CategoryDto
                {
                    Id = pc.Category.Id,
                    Name = pc.Category.Name,
                    Description= pc.Category.Description,
                }).ToList();
            return dto;
        }
        public async Task<ProductDto> GetProductWithCategoryAsync(int id)
        {
            var product = await _uow.Products.GetProductWithCategory(id);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> UpdateProductAsync(int id, ProductUpdateDto dto)
        {
            var product = await _uow.Products.GetByIDWithCategoriesAsync(id);
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.ProductCategories.Clear();
            foreach (var catId in dto.CategoryIds)
            {
                product.ProductCategories.Add(new ProductCategory
                {
                    CategoryId = catId,
                    ProductId = product.Id
                });
            }
            await _uow.Products.UpdateAsync(product);
            await _uow.CommitAsync();
            return true;
        }

        public async Task<ProductDto?> GetProductForEditAsync(int id)
        {
            var product = await _uow.Products.GetByIDWithCategoriesAsync(id);
            if (product == null)
            {
                return null;
            }
            return product.ToProductDto();
        }
    }
}
