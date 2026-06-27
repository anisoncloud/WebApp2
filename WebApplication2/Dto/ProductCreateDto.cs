namespace WebApplication2.Dto
{
    public class ProductCreateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public List<int> CategoryIds { get; set; } = new ();
    }
}
