using System.Collections.Generic;
using System.Threading.Tasks;
using RSVP.Domain.Entities;

namespace RSVP.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<Order> AddAsync(Order order);
        Task UpdateAsync(Order order);
        Task DeleteAsync(int id);
        Task<int> GetTotalCountAsync();
        Task<decimal> GetTotalRevenueAsync();
        Task<Dictionary<string, int>> GetEventDistributionAsync();
        Task<IEnumerable<TemplatePopularity>> GetPopularTemplatesAsync(int limit = 5);
    }

    public class TemplatePopularity
    {
        public int TemplateId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int OrderCount { get; set; }
    }
}
