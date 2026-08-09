using System;
using System.ComponentModel.DataAnnotations;

namespace RSVP.Application.DTOs
{
    public class OrderDto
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
        public string TemplateTitle { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
    }

    public class CreateOrderDto
    {
        [Required(ErrorMessage = "Имя клиента обязательно")]
        [StringLength(200, ErrorMessage = "Имя не должно превышать 200 символов")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Телефон обязателен")]
        [StringLength(50, ErrorMessage = "Телефон не должен превышать 50 символов")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Неверный формат Email")]
        [StringLength(200, ErrorMessage = "Email не должен превышать 200 символов")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Тип мероприятия обязателен")]
        [StringLength(100, ErrorMessage = "Тип мероприятия не должен превышать 100 символов")]
        public string EventType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата мероприятия обязательна")]
        public DateTime EventDate { get; set; }

        public string Comment { get; set; } = string.Empty;

        public bool IsAttending { get; set; } = true;
        public int GuestCount { get; set; } = 1;

        [Required(ErrorMessage = "Необходимо выбрать шаблон")]
        public int TemplateId { get; set; }
    }

    public class UpdateOrderStatusDto
    {
        [Required(ErrorMessage = "Статус обязателен")]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;
    }
}
