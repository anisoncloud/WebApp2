using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication2.ViewModels
{
    public class ProductListViewModel
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public string SearchKeyword { get; set; }
        public List<ProductViewModel> CategoryOptions { get; set; } = new();
    }
}
