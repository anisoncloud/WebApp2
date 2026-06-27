using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Dto
{
    public class CategoryCreateDto
    {
        [Required(ErrorMessage ="Category name can not be Empty")]
        [MaxLength(200, ErrorMessage ="Charecter Length not more than 200.")]
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
    }
}
