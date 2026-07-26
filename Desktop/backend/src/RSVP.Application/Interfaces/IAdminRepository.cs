using System.Threading.Tasks;
using RSVP.Domain.Entities;

namespace RSVP.Application.Interfaces
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByUsernameAsync(string username);
        Task<Admin?> GetByIdAsync(int id);
        Task<Admin> AddAsync(Admin admin);
    }
}
