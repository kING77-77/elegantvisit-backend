using System.ComponentModel.DataAnnotations;

namespace RSVP.Application.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(100, ErrorMessage = "Название категории не должно превышать 100 символов")]
        public string Name { get; set; } = string.Empty;
    }
}
