using System.Threading.Tasks;
using RSVP.Application.DTOs;
using RSVP.Domain.Entities;

namespace RSVP.Application.Interfaces
{
    public interface ITelegramService
    {
        Task SendDirectNotificationAsync(long chatId, Order order, string templateTitle);
        Task SendTelegramMessageAsync(long chatId, string text);
        Task<TelegramConnectLinkDto?> GenerateConnectLinkAsync(string username);
        Task ProcessWebhookUpdateAsync(TelegramWebhookUpdate update);
        Task<TelegramStatusDto?> GetStatusAsync(string username);
        Task DisconnectAsync(string username);
    }
}
