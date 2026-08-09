using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;
using RSVP.Infrastructure.Data;

namespace RSVP.Infrastructure.Repositories
{
    public class TemplateRepository : ITemplateRepository
    {
        private readonly RsvpDbContext _context;

        public TemplateRepository(RsvpDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Template>> GetAllAsync(int? categoryId = null, string? search = null)
        {
            IQueryable<Template> query = _context.Templates.Include(t => t.Category);

            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.Title.Contains(search) || t.Description.Contains(search));
            }

            return await query.OrderBy(t => t.Title == "Золотая роскошь" ? 0 : 1).ThenBy(t => t.Id).ToListAsync();
        }

        public async Task<Template?> GetByIdAsync(int id)
        {
            return await _context.Templates.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Template> AddAsync(Template template)
        {
            await _context.Templates.AddAsync(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task UpdateAsync(Template template)
        {
            _context.Entry(template).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var template = await _context.Templates.FindAsync(id);
            if (template != null)
            {
                var orders = await _context.Orders.Where(o => o.TemplateId == id).ToListAsync();
                foreach (var order in orders)
                {
                    order.TemplateId = null;
                }
                _context.Templates.Remove(template);
                await _context.SaveChangesAsync();
            }
        }
    }
}
