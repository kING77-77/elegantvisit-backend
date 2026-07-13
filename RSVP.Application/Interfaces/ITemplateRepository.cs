using System.Collections.Generic;
using System.Threading.Tasks;
using RSVP.Domain.Entities;

namespace RSVP.Application.Interfaces
{
    public interface ITemplateRepository
    {
        Task<IEnumerable<Template>> GetAllAsync(int? categoryId = null, string? search = null);
        Task<Template?> GetByIdAsync(int id);
        Task<Template> AddAsync(Template template);
        Task UpdateAsync(Template template);
        Task DeleteAsync(int id);
    }
}
