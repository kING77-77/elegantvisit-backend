using System;

namespace RSVP.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Comment { get; set; } = string.Empty;
        public bool IsAttending { get; set; } = true;
        public int GuestCount { get; set; } = 1;
        public int? TemplateId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Template? Template { get; set; }
    }
}
