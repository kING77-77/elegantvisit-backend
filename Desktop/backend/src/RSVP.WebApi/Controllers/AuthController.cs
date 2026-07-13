using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RSVP.Application.DTOs;
using RSVP.Application.Services;

namespace RSVP.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AdminLoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.LoginAsync(dto);
            if (result == null)
            {
                return Unauthorized(new { message = "Неверное имя пользователя или пароль" });
            }

            return Ok(result);
        }
    }
}
