namespace WebApplication2.Models
{
    public class ProductCategory : BaseEntity
    {
        public int ProductId {  get; set; }
        public int CategoryId { get; set; }
        public Product Product { get; set; } = default!;
        public Category Category { get; set; } = default!;
    }
}
