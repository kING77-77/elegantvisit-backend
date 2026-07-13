using System;
using System.ComponentModel.DataAnnotations;

namespace RSVP.Application.DTOs
{
    public class TemplatePricesDto
    {
        public decimal En { get; set; }
        public decimal Ru { get; set; }
        public decimal Hy { get; set; }
        public decimal Ka { get; set; }
    }

    public class TemplateDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public TemplatePricesDto Prices { get; set; } = new TemplatePricesDto();
    }

    public class CreateTemplateDto
    {
        [Required(ErrorMessage = "Название шаблона обязательно")]
        [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0, 1000000, ErrorMessage = "Цена должна быть положительным числом")]
        public decimal Price { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Категория обязательна")]
        public int CategoryId { get; set; }

        public TemplatePricesDto Prices { get; set; } = new TemplatePricesDto();
    }
}
