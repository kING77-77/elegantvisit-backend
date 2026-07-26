using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using RSVP.Application.DTOs;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;

namespace RSVP.Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ITemplateRepository _templateRepository;
        private readonly IAdminRepository _adminRepository;
        private readonly ITelegramService _telegramService;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepository,
            ITemplateRepository templateRepository,
            IAdminRepository adminRepository,
            ITelegramService telegramService,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _templateRepository = templateRepository;
            _adminRepository = adminRepository;
            _telegramService = telegramService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
        {
            var order = _mapper.Map<Order>(dto);
            order.Status = "Pending";
            
            // Save to database
            var result = await _orderRepository.AddAsync(order);

            // Fetch template title and owner for notification routing
            string templateTitle = "Неизвестный шаблон";
            var template = await _templateRepository.GetByIdAsync(dto.TemplateId);
            
            if (template != null)
            {
                templateTitle = template.Title;
            }

            // Flow 1: Business Admin Order Notification (sent to AdminTelegram__ChatId)
            try
            {
                await _telegramService.SendAdminOrderNotificationAsync(result, templateTitle);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Failed to send Admin Order notification: {ex.Message}");
            }

            // Flow 2: Client RSVP Notification (sent to invitation owner's Admin.TelegramChatId)
            if (template != null && template.AdminId.HasValue)
            {
                var owner = await _adminRepository.GetByIdAsync(template.AdminId.Value);
                if (owner?.TelegramChatId.HasValue == true)
                {
                    try
                    {
                        await _telegramService.SendClientRsvpNotificationAsync(owner.TelegramChatId.Value, result, templateTitle);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Error] Failed to send Client RSVP notification to {owner.Username}: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine($"[Warning] Template {dto.TemplateId} owner (AdminId: {template.AdminId.Value}) has no connected Telegram account. Client RSVP notification skipped.");
                }
            }
            else
            {
                Console.WriteLine($"[Warning] Template {dto.TemplateId} has no assigned AdminId owner. Client RSVP notification skipped.");
            }

            return _mapper.Map<OrderDto>(result);
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var existing = await _orderRepository.GetByIdAsync(id);
            if (existing != null)
            {
                existing.Status = status;
                await _orderRepository.UpdateAsync(existing);
            }
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalOrders = await _orderRepository.GetTotalCountAsync();
            var totalRevenue = await _orderRepository.GetTotalRevenueAsync();
            var eventDistribution = await _orderRepository.GetEventDistributionAsync();
            var popularTemplates = await _orderRepository.GetPopularTemplatesAsync();

            return new DashboardStatsDto
            {
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                EventDistribution = eventDistribution,
                PopularTemplates = _mapper.Map<List<PopularTemplateDto>>(popularTemplates)
            };
        }
    }
}
