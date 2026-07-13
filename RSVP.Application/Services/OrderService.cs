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
        private readonly ITelegramService _telegramService;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepository,
            ITemplateRepository templateRepository,
            ITelegramService telegramService,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _templateRepository = templateRepository;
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

            // Fetch template title for notification
            string templateTitle = "Неизвестный шаблон";
            var template = await _templateRepository.GetByIdAsync(dto.TemplateId);
            if (template != null)
            {
                templateTitle = template.Title;
            }

            // Fire and forget (or await) Telegram Bot notification
            try
            {
                await _telegramService.SendOrderNotificationAsync(result, templateTitle);
            }
            catch
            {
                // Log and ignore to prevent order failure if Telegram is configured incorrectly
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
