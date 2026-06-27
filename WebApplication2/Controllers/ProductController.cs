using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Dto;
using WebApplication2.IService;
using WebApplication2.ViewModels;

namespace WebApplication2.Controllers
{
    public class ProductController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        public ProductController(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var product = await _productService.GetAllProductsAsync();
            return View(product);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            return View();
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            await _productService.CreateProductAsync(dto);
            return RedirectToAction("Index");
        }
        /*[HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            //var product = await _productService.GetProductByIdAsync(id);
            var product = await _productService.GetProductWithCategoryAsync(id);
            var dto = new ProductUpdateDto
            {
                Name = product.Name,
                Description = product.Description,
                CategoryIds = product.Categories.Select(c => c.Id).ToList(),
            };             
            return View(dto);
        }*/
        /*[HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult>Edit(int id, ProductUpdateDto dto)
        {

        }*/

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _productService.GetProductForEditAsync(id);
            if (dto == null)
            {
                return NotFound();
            }
            var vm = dto.ToFormViewModel();
            var categories = await _categoryService.GetAllCategoriesAsync();
            vm.CategoryOptions = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = vm.SelectedCategoryIds.Contains(c.Id)
            }).ToList();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductFormViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                vm.CategoryOptions = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = vm.SelectedCategoryIds.Contains(c.Id)
                }).ToList();
                //return View(vm);
            }
            var dto = vm.ToUpdateDto();
            var success = await _productService.UpdateProductAsync(id, dto);
            if (!success)
            {
                return NotFound();
            }
            TempData["Success"] = "Product Updated Successfully";
            return RedirectToAction("Index"); 
        }
    }
}
