using System;

namespace RSVP.Domain.Entities
{
    public class TemplatePrices
    {
        public decimal En { get; set; }
        public decimal Ru { get; set; }
        public decimal Hy { get; set; }
        public decimal Ka { get; set; }
    }

    public class Template
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int? AdminId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public TemplatePrices Prices { get; set; } = new TemplatePrices();

        // Navigation properties
        public Category? Category { get; set; }
        public Admin? Admin { get; set; }
    }
}
