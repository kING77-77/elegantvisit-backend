using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using RSVP.Application.DTOs;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;

namespace RSVP.Application.Services
{
    public class TemplateService
    {
        private readonly ITemplateRepository _templateRepository;
        private readonly IAdminRepository _adminRepository;
        private readonly IMapper _mapper;

        public TemplateService(
            ITemplateRepository templateRepository,
            IAdminRepository adminRepository,
            IMapper mapper)
        {
            _templateRepository = templateRepository;
            _adminRepository = adminRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TemplateDto>> GetAllAsync(int? categoryId = null, string? search = null)
        {
            var templates = await _templateRepository.GetAllAsync(categoryId, search);
            return _mapper.Map<IEnumerable<TemplateDto>>(templates);
        }

        public async Task<TemplateDto?> GetByIdAsync(int id)
        {
            var template = await _templateRepository.GetByIdAsync(id);
            return _mapper.Map<TemplateDto>(template);
        }

        public async Task<TemplateDto> CreateAsync(CreateTemplateDto dto, string? creatorUsername = null)
        {
            if (dto.Prices.En < 0 ||
                dto.Prices.Ru < 0 ||
                dto.Prices.Hy < 0 ||
                dto.Prices.Ka < 0)
            {
                throw new ArgumentException("Prices cannot be negative.");
            }

            var template = _mapper.Map<Template>(dto);
            
            template.Prices.En = dto.Prices.En;
            template.Prices.Ru = dto.Prices.Ru;
            template.Prices.Hy = dto.Prices.Hy;
            template.Prices.Ka = dto.Prices.Ka;

            if (!string.IsNullOrWhiteSpace(creatorUsername))
            {
                var admin = await _adminRepository.GetByUsernameAsync(creatorUsername);
                if (admin != null)
                {
                    template.AdminId = admin.Id;
                }
            }

            var result = await _templateRepository.AddAsync(template);
            return _mapper.Map<TemplateDto>(result);
        }

        public async Task UpdateAsync(int id, CreateTemplateDto dto)
        {
            if (dto.Prices.En < 0 ||
                dto.Prices.Ru < 0 ||
                dto.Prices.Hy < 0 ||
                dto.Prices.Ka < 0)
            {
                throw new ArgumentException("Prices cannot be negative.");
            }

            var existing = await _templateRepository.GetByIdAsync(id);
            if (existing != null)
            {
                _mapper.Map(dto, existing);
                
                existing.Prices.En = dto.Prices.En;
                existing.Prices.Ru = dto.Prices.Ru;
                existing.Prices.Hy = dto.Prices.Hy;
                existing.Prices.Ka = dto.Prices.Ka;

                await _templateRepository.UpdateAsync(existing);
            }
        }

        public async Task DeleteAsync(int id)
        {
            await _templateRepository.DeleteAsync(id);
        }
    }
}
