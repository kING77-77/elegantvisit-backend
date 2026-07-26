using System;

namespace RSVP.Domain.Entities
{
    public class Admin
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Telegram Connection fields
        public long? TelegramChatId { get; set; }
        public string? TelegramUsername { get; set; }
        public DateTime? TelegramConnectedAt { get; set; }
        public string? TelegramConnectToken { get; set; }
        public DateTime? TelegramConnectTokenExpiresAt { get; set; }
    }
}
