namespace WebApplication2.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string CategoryNames {  get; set; }
        public bool ? IsDeleted { get; set; }
    }
}
