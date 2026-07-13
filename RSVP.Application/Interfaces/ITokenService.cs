using RSVP.Domain.Entities;

namespace RSVP.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(Admin admin);
    }
}
