using WebApplication2.Dto;

namespace WebApplication2.ViewModels
{
    public static class ProductViewModelMappings
    {
        public static ProductViewModel ToViewModel(this ProductDto dto)
        {
            return new()
            {
                Id = dto.Id,
                Name = dto.Name,
                IsDeleted = dto.IsDeleted,
                CategoryNames = string.Join(", ", dto.Categories.Select(c => c.Name)),
            };
        }

        public static ProductFormViewModel ToFormViewModel(this ProductDto dto)
        {
            return new()
            {
                Id = dto.Id,
                Name = dto.Name,
                SelectedCategoryIds = dto.Categories.Select(c => c.Id).ToList()
            };
        }

        public static ProductCreateDto ToCreateDto(this ProductFormViewModel vm)
        {
            return new ProductCreateDto()
            {
                Name = vm.Name,
                Description = vm.Description,
                CategoryIds = vm.SelectedCategoryIds
            };
        }
        public static ProductUpdateDto ToUpdateDto(this ProductFormViewModel vm) 
        {
            return new()
            {
                Name = vm.Name,
                Description = vm.Description,
                CategoryIds = vm.SelectedCategoryIds
            };
        }
    }
}
