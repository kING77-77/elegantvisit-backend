using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RSVP.Application.DTOs;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;
using RSVP.Infrastructure.Data;

namespace RSVP.Infrastructure.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly RsvpDbContext _context;
        private readonly ILogger<TelegramService> _logger;

        public TelegramService(
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            RsvpDbContext context,
            ILogger<TelegramService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _context = context;
            _logger = logger;
        }

        private string GetAdminBotToken()
        {
            return Environment.GetEnvironmentVariable("AdminTelegram__BotToken")
                ?? _config["AdminTelegram:BotToken"]
                ?? _config["AdminTelegramSettings:BotToken"]
                ?? GetClientBotToken();
        }

        private string GetAdminChatId()
        {
            return Environment.GetEnvironmentVariable("AdminTelegram__ChatId")
                ?? _config["AdminTelegram:ChatId"]
                ?? _config["AdminTelegramSettings:ChatId"]
                ?? _config["TelegramSettings:ChatId"]
                ?? string.Empty;
        }

        private string GetClientBotToken()
        {
            return Environment.GetEnvironmentVariable("TelegramSettings__BotToken")
                ?? Environment.GetEnvironmentVariable("Telegram__BotToken")
                ?? _config["TelegramSettings:BotToken"]
                ?? _config["Telegram:BotToken"]
                ?? string.Empty;
        }

        private string GetClientBotUsername()
        {
            return Environment.GetEnvironmentVariable("TelegramSettings__BotUsername")
                ?? Environment.GetEnvironmentVariable("Telegram__BotUsername")
                ?? _config["TelegramSettings:BotUsername"]
                ?? _config["Telegram:BotUsername"]
                ?? string.Empty;
        }

        public async Task SendAdminOrderNotificationAsync(Order order, string templateTitle)
        {
            var token = GetAdminBotToken();
            var chatId = GetAdminChatId();

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId) ||
                token == "YOUR_TELEGRAM_BOT_TOKEN_HERE" || chatId == "YOUR_TELEGRAM_CHAT_ID_HERE")
            {
                _logger.LogWarning("Admin Telegram bot token or ChatId is not configured. Admin notification skipped.");
                return;
            }

            var messageBuilder = new StringBuilder();
            messageBuilder.AppendLine("🔔 *Новый заказ*");
            messageBuilder.AppendLine();
            messageBuilder.AppendLine($"👤 *Имя:* {order.CustomerName}");
            messageBuilder.AppendLine($"📞 *Телефон:* {order.Phone}");
            messageBuilder.AppendLine($"📧 *Email:* {order.Email}");
            messageBuilder.AppendLine($"🎉 *Мероприятие:* {order.EventType}");
            messageBuilder.AppendLine($"📅 *Дата:* {order.EventDate:dd.MM.yyyy}");
            messageBuilder.AppendLine($"📝 *Комментарий:* {(string.IsNullOrWhiteSpace(order.Comment) ? "-" : order.Comment)}");
            messageBuilder.AppendLine($"🎨 *Шаблон:* {templateTitle}");

            await SendTelegramMessageInternalAsync(token, chatId, messageBuilder.ToString());
        }

        public async Task SendClientRsvpNotificationAsync(long chatId, Order order, string templateTitle)
        {
            var token = GetClientBotToken();
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("Client Telegram bot token is not configured. Client RSVP notification skipped.");
                return;
            }

            var attendanceStr = order.IsAttending ? "Да" : "Нет";
            var guestCount = order.GuestCount > 0 ? order.GuestCount : 1;
            var comment = string.IsNullOrWhiteSpace(order.Comment) ? "-" : order.Comment;

            var messageBuilder = new StringBuilder();
            messageBuilder.AppendLine("🔔 *Новый RSVP-ответ*");
            messageBuilder.AppendLine();
            messageBuilder.AppendLine($"🎨 *Приглашение:* {templateTitle}");
            messageBuilder.AppendLine($"👤 *Имя:* {order.CustomerName}");
            messageBuilder.AppendLine($"✅ *Присутствие:* {attendanceStr}");
            messageBuilder.AppendLine($"👥 *Количество гостей:* {guestCount}");
            messageBuilder.AppendLine($"📞 *Телефон:* {order.Phone}");
            messageBuilder.AppendLine($"📝 *Сообщение:* {comment}");

            await SendTelegramMessageInternalAsync(token, chatId.ToString(), messageBuilder.ToString());
        }

        public async Task SendTelegramMessageAsync(long chatId, string text, string? botToken = null)
        {
            var token = !string.IsNullOrWhiteSpace(botToken) ? botToken : GetClientBotToken();
            if (string.IsNullOrWhiteSpace(token)) return;

            await SendTelegramMessageInternalAsync(token, chatId.ToString(), text);
        }

        private async Task SendTelegramMessageInternalAsync(string botToken, string chatId, string text)
        {
            var payload = new
            {
                chat_id = chatId,
                text = text,
                parse_mode = "Markdown"
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var url = $"https://api.telegram.org/bot{botToken}/sendMessage";

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to send Telegram message to chatId {chatId}. Status: {response.StatusCode}, Body: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception sending Telegram message to chatId {chatId}.");
            }
        }

        public async Task<TelegramConnectLinkDto?> GenerateConnectLinkAsync(string username)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
            if (admin == null) return null;

            var tokenBytes = RandomNumberGenerator.GetBytes(16);
            var token = Convert.ToHexString(tokenBytes).ToLowerInvariant();
            var expiresAt = DateTime.UtcNow.AddMinutes(15);

            admin.TelegramConnectToken = token;
            admin.TelegramConnectTokenExpiresAt = expiresAt;

            await _context.SaveChangesAsync();

            var botUsername = GetClientBotUsername();
            var url = $"https://t.me/{botUsername}?start=connect_{token}";

            return new TelegramConnectLinkDto
            {
                Url = url,
                ExpiresAt = expiresAt
            };
        }

        public async Task ProcessWebhookUpdateAsync(TelegramWebhookUpdate update)
        {
            var message = update?.Message;
            if (message == null || string.IsNullOrWhiteSpace(message.Text)) return;

            var text = message.Text.Trim();
            if (text.StartsWith("/start connect_"))
            {
                var token = text.Substring("/start connect_".Length).Trim();
                var chatId = message.Chat.Id;
                var telegramUsername = message.From?.Username;

                var admin = await _context.Admins.FirstOrDefaultAsync(a => a.TelegramConnectToken == token);
                if (admin != null && admin.TelegramConnectTokenExpiresAt.HasValue && admin.TelegramConnectTokenExpiresAt.Value >= DateTime.UtcNow)
                {
                    // Overwrite Telegram details upon reconnection
                    admin.TelegramChatId = chatId;
                    admin.TelegramUsername = telegramUsername;
                    admin.TelegramConnectedAt = DateTime.UtcNow;
                    admin.TelegramConnectToken = null;
                    admin.TelegramConnectTokenExpiresAt = null;

                    await _context.SaveChangesAsync();

                    _logger.LogInformation($"Telegram chat ID {chatId} successfully connected for admin {admin.Username}.");
                    await SendTelegramMessageAsync(chatId, "Telegram успешно подключён. Теперь сюда будут приходить новые RSVP-ответы.");
                }
                else
                {
                    _logger.LogWarning($"Invalid or expired Telegram connect token: {token}");
                    await SendTelegramMessageAsync(chatId, "Ссылка для подключения недействительна или ее срок действия истек. Запросите новую ссылку в панели управления.");
                }
            }
        }

        public async Task<TelegramStatusDto?> GetStatusAsync(string username)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
            if (admin == null) return null;

            return new TelegramStatusDto
            {
                Connected = admin.TelegramChatId.HasValue,
                Username = admin.TelegramUsername,
                ConnectedAt = admin.TelegramConnectedAt
            };
        }

        public async Task DisconnectAsync(string username)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
            if (admin != null)
            {
                admin.TelegramChatId = null;
                admin.TelegramUsername = null;
                admin.TelegramConnectedAt = null;
                admin.TelegramConnectToken = null;
                admin.TelegramConnectTokenExpiresAt = null;

                await _context.SaveChangesAsync();
                _logger.LogInformation($"Telegram disconnected for admin {username}.");
            }
        }
    }
}
