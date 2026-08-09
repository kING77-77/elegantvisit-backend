using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;
using RSVP.Infrastructure.Data;

namespace RSVP.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly RsvpDbContext _context;

        public OrderRepository(RsvpDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders.Include(o => o.Template).OrderByDescending(o => o.CreatedAt).ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders.Include(o => o.Template).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Order> AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task UpdateAsync(Order order)
        {
            _context.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Orders.CountAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _context.Orders
                .Include(o => o.Template)
                .Where(o => o.Status != "Cancelled")
                .SumAsync(o => o.Template != null ? o.Template.Price : 0);
        }

        public async Task<Dictionary<string, int>> GetEventDistributionAsync()
        {
            var data = await _context.Orders
                .GroupBy(o => o.EventType)
                .Select(g => new { EventType = g.Key, Count = g.Count() })
                .ToListAsync();

            return data.ToDictionary(x => x.EventType, x => x.Count);
        }

        public async Task<IEnumerable<TemplatePopularity>> GetPopularTemplatesAsync(int limit = 5)
        {
            return await _context.Orders
                .Where(o => o.TemplateId.HasValue)
                .GroupBy(o => new { TemplateId = o.TemplateId!.Value, Title = o.Template != null ? o.Template.Title : "Unknown" })
                .Select(g => new TemplatePopularity
                {
                    TemplateId = g.Key.TemplateId,
                    Title = g.Key.Title,
                    OrderCount = g.Count()
                })
                .OrderByDescending(x => x.OrderCount)
                .Take(limit)
                .ToListAsync();
        }
    }
}
