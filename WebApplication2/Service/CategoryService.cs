using AutoMapper;
using WebApplication2.Dto;
using WebApplication2.IService;
using WebApplication2.Models;

namespace WebApplication2.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public CategoryService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            await _uow.Categories.AddAsync(category);
            await _uow.CommitAsync();
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _uow.Categories.GetAllFromDbAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }
        public IQueryable<CategoryDto> GetAllCategories()
        {
            throw new NotImplementedException();
        }
        public async Task<CategoryDto> GetCategoryByIDAsync(int id)
        {
            var category =  await _uow.Categories.GetByIdAsync(id);
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, CategoryUpdateDto dto)
        {
            var category = await _uow.Categories.GetByIdAsync(id);
            category.Name = dto.Name;
            category.Description = dto.Description;
            await _uow.Categories.UpdateAsync(category);
            await _uow.CommitAsync();
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _uow.Categories.DeleteAsync(id);
            await _uow.CommitAsync();
        }
    }
}
