using System.Threading.Tasks;
using RSVP.Domain.Entities;

namespace RSVP.Application.Interfaces
{
    public interface ITelegramService
    {
        Task SendOrderNotificationAsync(Order order, string templateTitle);
    }
}
