using System.Threading.Tasks;
using RSVP.Application.DTOs;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;

namespace RSVP.Application.Services
{
    public class AuthService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(
            IAdminRepository adminRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _adminRepository = adminRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AdminDto?> LoginAsync(AdminLoginDto dto)
        {
            var admin = await _adminRepository.GetByUsernameAsync(dto.Username);
            if (admin == null)
            {
                return null;
            }

            var isValid = _passwordHasher.VerifyPassword(dto.Password, admin.PasswordHash);
            if (!isValid)
            {
                return null;
            }

            var token = _tokenService.GenerateToken(admin);

            return new AdminDto
            {
                Username = admin.Username,
                Token = token
            };
        }
    }
}
