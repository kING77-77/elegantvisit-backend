using System.Collections.Generic;

namespace RSVP.Application.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public Dictionary<string, int> EventDistribution { get; set; } = new Dictionary<string, int>();
        public List<PopularTemplateDto> PopularTemplates { get; set; } = new List<PopularTemplateDto>();
    }

    public class PopularTemplateDto
    {
        public int TemplateId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int OrderCount { get; set; }
    }
}
