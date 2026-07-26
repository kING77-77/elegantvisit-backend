using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using RSVP.Application.DTOs;
using RSVP.Application.Interfaces;

namespace RSVP.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TelegramController : ControllerBase
    {
        private readonly ITelegramService _telegramService;
        private readonly IConfiguration _config;

        public TelegramController(ITelegramService telegramService, IConfiguration config)
        {
            _telegramService = telegramService;
            _config = config;
        }

        private string? GetCurrentUsername()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value 
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? User.Identity?.Name;
        }

        [HttpPost("connect-link")]
        [Authorize]
        public async Task<IActionResult> GenerateConnectLink()
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized();
            }

            var result = await _telegramService.GenerateConnectLinkAsync(username);
            if (result == null)
            {
                return NotFound(new { message = "Пользователь не найден" });
            }

            return Ok(result);
        }

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook([FromBody] TelegramWebhookUpdate update)
        {
            // Verify secret webhook token header if configured
            var secretToken = Environment.GetEnvironmentVariable("Telegram__WebhookSecret")
                ?? _config["Telegram:WebhookSecret"]
                ?? _config["TelegramSettings:WebhookSecret"];

            if (!string.IsNullOrWhiteSpace(secretToken))
            {
                if (!Request.Headers.TryGetValue("X-Telegram-Bot-Api-Secret-Token", out var headerValue) ||
                    headerValue != secretToken)
                {
                    // Return 200 OK even on header mismatch to prevent Telegram API retry loop
                    return Ok(new { ok = false, message = "Invalid secret token" });
                }
            }

            try
            {
                if (update != null)
                {
                    await _telegramService.ProcessWebhookUpdateAsync(update);
                }
            }
            catch
            {
                // Ignore internal exceptions to ensure HTTP 200 is always returned to Telegram
            }

            return Ok(new { ok = true });
        }

        [HttpGet("status")]
        [Authorize]
        public async Task<IActionResult> GetStatus()
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized();
            }

            var status = await _telegramService.GetStatusAsync(username);
            if (status == null)
            {
                return NotFound(new { message = "Пользователь не найден" });
            }

            return Ok(status);
        }

        [HttpDelete("disconnect")]
        [Authorize]
        public async Task<IActionResult> Disconnect()
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized();
            }

            await _telegramService.DisconnectAsync(username);
            return NoContent();
        }
    }
}
