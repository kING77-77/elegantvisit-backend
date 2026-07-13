using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;

namespace RSVP.Infrastructure.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<TelegramService> _logger;

        public TelegramService(
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            ILogger<TelegramService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _logger = logger;
        }

        public async Task SendOrderNotificationAsync(Order order, string templateTitle)
        {
            var settings = _config.GetSection("TelegramSettings");
            var token = settings.GetValue<string>("BotToken");
            var chatId = settings.GetValue<string>("ChatId");

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId) || 
                token == "YOUR_TELEGRAM_BOT_TOKEN_HERE" || chatId == "YOUR_TELEGRAM_CHAT_ID_HERE")
            {
                _logger.LogWarning("Telegram bot token or ChatId is not configured. Notification skipped.");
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

            var payload = new
            {
                chat_id = chatId,
                text = messageBuilder.ToString(),
                parse_mode = "Markdown"
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"https://api.telegram.org/bot{token}/sendMessage";
            
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to send Telegram notification. Status code: {response.StatusCode}. Response: {responseBody}");
                }
                else
                {
                    _logger.LogInformation("Telegram notification sent successfully.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending Telegram notification.");
            }
        }
    }
}
