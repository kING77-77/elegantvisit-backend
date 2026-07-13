using AutoMapper;
using RSVP.Application.DTOs;
using RSVP.Domain.Entities;
using RSVP.Application.Interfaces;

namespace RSVP.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category mappings
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<CreateCategoryDto, Category>();

            // Template mappings
            CreateMap<TemplatePrices, TemplatePricesDto>().ReverseMap();
            CreateMap<Template, TemplateDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty));
            CreateMap<CreateTemplateDto, Template>();

            // Order mappings
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.TemplateTitle, opt => opt.MapFrom(src => src.Template != null ? src.Template.Title : string.Empty));
            CreateMap<CreateOrderDto, Order>();

            // Stats mapping
            CreateMap<TemplatePopularity, PopularTemplateDto>();
        }
    }
}
