using HIT.BLL.Interfaces.PF;
using HIT.BLL.Mappers;
using HIT.Common.DTOs.PF;
using HIT.Common.Interfaces;
using HIT.Common.Validators;
using HIT.DAL.Interfaces.PF;
using HIT.DAL.Models.PF;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.PF
{
    public class PFSettingsService : IPFSettingsService
    {
        private readonly IPFSettingsRepository _PFsettingsRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public PFSettingsService(IPFSettingsRepository pFsettingsRepository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _PFsettingsRepository = pFsettingsRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<CreatePFSettingsResponse?> GetPFSettingsByIdAsync(int PFSettingsId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var PFSettings = await _PFsettingsRepository.GetPFSettingsByIdAsync(PFSettingsId, companyId);
                if (PFSettings == null) return null;

                return PFSettings == null ? null : PFSettingsMapper.ToDto(PFSettings);

            }
            
          catch (Exception ex)
            {
                Console.WriteLine("[ERROR] PFSettings.GetPFSettingsByIdAsync: " + ex.Message);
                throw;
            }


        }


        public async Task<List<CreatePFSettingsResponse>> GetAllPFSettingsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var pfSettingsAll = await _PFsettingsRepository.GetAllPFSettingsAsync(companyId);

                if (pfSettingsAll == null || !pfSettingsAll.Any())
                    return new List<CreatePFSettingsResponse>();

                return PFSettingsMapper.ToDto(pfSettingsAll);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] PFSettings.GetAllPFSettingsAsync: " + ex.Message);
                throw;
            }
        }

        public async Task<CreatePFSettingsResponse> CreatePFSettingsAsync(createPFSettingsRequest request)
        {
            try
            {
                if (request == null)
                    throw new ArgumentNullException(nameof(request), "Invalid Request");

                int companyId = GetCurrentCompanyId();
                Console.WriteLine($"[DEBUG] companyId: {companyId}");

                var userName = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name ||
                        c.Type == "name" ||
                        c.Type.EndsWith("/name"))?.Value;

                if (string.IsNullOrWhiteSpace(userName))
                    throw new ArgumentException("CreatedBy is required.");

                Console.WriteLine($"[DEBUG] userName: {userName}");
                Console.WriteLine($"[DEBUG] Request: {System.Text.Json.JsonSerializer.Serialize(request)}");

                // Validate request
                PFSettingsValidator.ValidateCreate(request, companyId, userName);
                Console.WriteLine("[DEBUG] Validation passed");

                // Map request → entity
                var entity = PFSettingsMapper.ToEntity(request, userName, companyId);
                Console.WriteLine($"[DEBUG] Mapped entity: {System.Text.Json.JsonSerializer.Serialize(entity)}");

                // Insert and get generated ID
                var createdId = await _PFsettingsRepository.CreatePFSettingsAsync(entity);
                Console.WriteLine($"[DEBUG] Created ID: {createdId}");

                // Set the generated ID in entity
                entity.PFSettingsId = createdId;

                // Return full DTO
                var dto = PFSettingsMapper.ToDto(entity);
                Console.WriteLine($"[DEBUG] Returning DTO: {System.Text.Json.JsonSerializer.Serialize(dto)}");

                return dto;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreatePFSettingsAsync failed: " + ex.ToString());
                throw;
            }
        }


        public async Task<UpdatePFSettingsResponse> UpdatePFSettingsAsync(int id, UpdatePFSettingsRequest request)
        {
            int companyId = GetCurrentCompanyId();
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Request cannot be null.");

            // Get existing record by route ID + company
            var existing = await _PFsettingsRepository.GetPFSettingsByIdAsync(id, companyId);
            if (existing == null)
                throw new KeyNotFoundException($"PFSettings with ID {id} not found.");

            // Track who updated
            var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "system";
            existing.UpdatedBy = userName;
            existing.UpdatedAt = DateTime.UtcNow;

            // Map new values (partial update)
            existing = PFSettingsMapper.ToEntity(request, existing);

            PFSettingsValidator.ValidateUpdate(existing);

            await _PFsettingsRepository.UpdatePFSettingsAsync(existing);

            return PFSettingsMapper.ToUpdateDto(existing);
        }












































        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

    }
}
