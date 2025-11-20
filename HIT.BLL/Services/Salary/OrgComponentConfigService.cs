using HIT.BLL.Interfaces.Salary;
using HIT.Common.DTOs.Salary;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models.Salary;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Salary
{
    public class OrgComponentConfigService : IOrgComponentConfigService
    {
        private readonly IOrgComponentConfigRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;


        public OrgComponentConfigService(
            IOrgComponentConfigRepository repository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor



            )
        {
            _repository = repository;

            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<OrgComponentConfigDto>> GetAllComponentsAsync(int orgId )
        {
            int companyId = GetCurrentCompanyId();
            var entities = await _repository.GetComponentConfigsByOrgAsync(orgId);
            return entities.Select(e => new OrgComponentConfigDto
            {
                ComponentConfigId = e.ComponentConfigId,
                OrgId = e.OrgId,
                ComponentName = e.ComponentName,
                IsEnabled = e.IsEnabled,
                CalculationType = e.CalculationType,
                PercentageValue = e.PercentageValue,
                FixedAmount = e.FixedAmount,
                CompanyId = companyId,
            });
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        public async Task<List<OrgComponentConfigDto>> UpdateComponentConfigAsync(List<OrgComponentConfigDto> components)
        {
            int companyId = GetCurrentCompanyId();

            var entities = components.Select(dto => new OrgComponentConfig
            {
                ComponentConfigId = dto.ComponentConfigId,
                OrgId = dto.OrgId,
                ComponentName = dto.ComponentName,
                IsEnabled = dto.IsEnabled,
                CalculationType = dto.CalculationType,
                PercentageValue = dto.PercentageValue,
                FixedAmount = dto.FixedAmount,
                CompanyId = companyId // <--- IMPORTANT
            }).ToList();

            var isSaved = await _repository.BulkUpsertComponentConfigsAsync(entities);

            if (!isSaved)
                return new List<OrgComponentConfigDto>(); // Return empty if save failed

            // Convert back to DTOs for return
            return entities.Select(e => new OrgComponentConfigDto
            {
                ComponentConfigId = e.ComponentConfigId,
                OrgId = e.OrgId,
                ComponentName = e.ComponentName,
                IsEnabled = e.IsEnabled,
                CalculationType = e.CalculationType,
                PercentageValue = e.PercentageValue,
                FixedAmount = e.FixedAmount,
                CompanyId = e.CompanyId
            }).ToList();
        }

        public async Task<OrgComponentConfigDto> GetComponentByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            return MapToDto(entity);
        }

        public async Task<OrgComponentConfigDto> UpdateComponentByIdAsync(int id, OrgComponentConfigDto dto)
        {
            var companyId = GetCurrentCompanyId();
            var entity = new OrgComponentConfig
            {
                ComponentConfigId = id,
                OrgId = dto.OrgId,
                ComponentName = dto.ComponentName,
                IsEnabled = dto.IsEnabled,
                CalculationType = dto.CalculationType,
                PercentageValue = dto.PercentageValue,
                FixedAmount = dto.FixedAmount,
                CompanyId = companyId
            };

            var updatedEntity = await _repository.UpdateByIdAsync(id, entity);
            return MapToDto(updatedEntity);
        }

        public async Task<bool> DeleteComponentByIdAsync(int id)
        {
            return await _repository.DeleteByIdAsync(id);
        }

        private OrgComponentConfigDto MapToDto(OrgComponentConfig entity)
        {
            return new OrgComponentConfigDto
            {
                ComponentConfigId = entity.ComponentConfigId,
                OrgId = entity.OrgId,
                ComponentName = entity.ComponentName,
                IsEnabled = entity.IsEnabled,
                CalculationType = entity.CalculationType,
                PercentageValue = entity.PercentageValue,
                FixedAmount = entity.FixedAmount,
                CompanyId= entity.CompanyId
            };
        }


    }
}
