using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Subscription.ModuleInterface;
using HIT.Common.DTOs.Subscription.ModuelModel;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Subscription.ModuleService
{
    public class ModuleSoftwareService : IModuleSoftwareService
    {
        private readonly IModuleSoftwareRepository _moduleSoftwareRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<ModuleSoftwareService> _logger;

        public ModuleSoftwareService(
            IModuleSoftwareRepository moduleSoftwareRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<ModuleSoftwareService> logger)
        {
            _moduleSoftwareRepository = moduleSoftwareRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
        }

        // 🔹 Create module (global or company-specific)
        // 🔹 Create Module: global (owner) or company-specific (user)
        public async Task<ModuleSoftwareResponse> CreateModuleSoftwareAsync(ModuleSoftwareRequest request, bool isGlobal = true)
        {
            if (request == null)
                throw new ModuleSoftwareException("Module creation request is missing.");

            try
            {
                int? companyId = null;
                int? createdBy = null;

                if (!isGlobal)
                {
                    companyId = GetCurrentCompanyId();
                    createdBy = GetCurrentUserId();
                }

                var module = new ModuleServices
                {
                    ModuleName = request.ModuleName?.Trim() ?? string.Empty,
                    Description = request.Description,
                    IsActive = request.IsActive ?? true,
                    CompanyId = companyId,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                if (string.IsNullOrWhiteSpace(module.ModuleName))
                    throw new ModuleSoftwareException("Module name is required.");

                var created = await _moduleSoftwareRepository.CreateModuleAsync(module);

                _logger.LogInformation("Module '{ModuleName}' created. Global: {IsGlobal}, CompanyId: {CompanyId}, CreatedBy: {CreatedBy}",
                    created.ModuleName, isGlobal, companyId, createdBy);

                return MapToResponse(created);
            }
            catch (ModuleSoftwareException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create module software.");
                throw new ModuleSoftwareException("Failed to create module.", ex);
            }
        }
        // 🔹 Get modules by module ID
        public async Task<List<ModuleSoftwareResponse>> GetByModuleIdAsync(int moduleId)
        {
            if (moduleId <= 0)
                throw new ModuleSoftwareException("Module ID must be greater than zero.");

            try
            {
                int? companyId = GetCurrentCompanyId();
                var modules = await _moduleSoftwareRepository.GetModulesByIdAsync(moduleId);

                var filtered = modules.Where(m => m.CompanyId == null || (companyId.HasValue && m.CompanyId == companyId)).ToList();

                _logger.LogInformation("Retrieved {Count} modules for module ID {ModuleId}", filtered.Count, moduleId);

                return filtered.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving module for ID {ModuleId}", moduleId);
                throw new ModuleSoftwareException("Failed to retrieve module software.", ex);
            }
        }

        // 🔹 Get all modules (company-specific + global)
        public async Task<List<ModuleSoftwareResponse>> GetAllModuleSoftwaresAsync()
        {
            try
            {
                int? companyId = GetCurrentCompanyId();
                var modules = await _moduleSoftwareRepository.GetModulesByCompanyAsync(companyId);

                _logger.LogInformation("Retrieved {Count} modules for company {CompanyId}", modules.Count, companyId);

                return modules.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all modules");
                throw new ModuleSoftwareException("Failed to retrieve module softwares.", ex);
            }
        }
        // 🔹 Get all modules for current user (global + company)
        public async Task<List<ModuleSoftwareResponse>> GetAllModulesForUserAsync()
        {
           

            try
            {
                int? companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

                // This will return both global modules (CompanyId IS NULL) and company-specific modules
                var allModules = await _moduleSoftwareRepository.GetModulesByCompanyAsync(companyId);

                return allModules.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all modules for user.");
                throw new ModuleSoftwareException("Failed to retrieve modules.", ex);
            }
        }

        // 🔹 Update module (company modules or global by owner/admin)
        // 🔹 Update module
        public async Task<ModuleSoftwareResponse> UpdateModuleSoftwareAsync(int moduleSoftwareId, ModuleSoftwareRequest request)
        {
            if (request == null)
                throw new ModuleSoftwareException("Update request is missing.");

            try
            {
                int? companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var existingModules = await _moduleSoftwareRepository.GetModulesByIdAsync(moduleSoftwareId);
                var existing = existingModules?.FirstOrDefault(m =>
                    m.ModuleId == moduleSoftwareId &&
                    (m.CompanyId == companyId || m.CompanyId == null));

                if (existing == null)
                    throw new ModuleSoftwareException("Module not found or access denied.");

                bool wasUpdated = false;
                if (!string.IsNullOrWhiteSpace(request.ModuleName)) { existing.ModuleName = request.ModuleName.Trim(); wasUpdated = true; }
                if (request.Description != null) { existing.Description = request.Description; wasUpdated = true; }
                if (request.IsActive.HasValue) { existing.IsActive = request.IsActive.Value; wasUpdated = true; }

                if (!wasUpdated)
                    throw new ModuleSoftwareException("No valid fields to update.");

                existing.UpdatedBy = userId;
                existing.UpdatedAt = DateTime.UtcNow;

                var updated = await _moduleSoftwareRepository.UpdateModuleAsync(existing);
                _logger.LogInformation("Module {ModuleId} updated by user {UserId}", moduleSoftwareId, userId);

                return MapToResponse(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating module {ModuleId}", moduleSoftwareId);
                throw new ModuleSoftwareException("Failed to update module.", ex);
            }
        }

        // 🔹 Get modules by IDs (filter company + global)
        public async Task<List<ModuleSoftwareResponse>> GetByModuleIdsAsync(List<int> moduleIds)
        {
            if (moduleIds == null || !moduleIds.Any())
                return new List<ModuleSoftwareResponse>();

            try
            {
                int? companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
                var modules = await _moduleSoftwareRepository.GetModulesByIdsAsync(moduleIds);

                var filteredModules = modules.Where(m => m.CompanyId == null || (companyId.HasValue && m.CompanyId == companyId)).ToList();

                _logger.LogInformation("Retrieved {Count} modules for {ModuleIdsCount} module IDs",
                    filteredModules.Count, moduleIds.Count);

                return filteredModules.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving modules for multiple IDs");
                throw new ModuleSoftwareException("Failed to retrieve modules.", ex);
            }
        }

        // 🔹 Private helpers
        private ModuleSoftwareResponse MapToResponse(ModuleServices module)
        {
            return new ModuleSoftwareResponse
            {
                ModuleId = module.ModuleId,
                ModuleName = module.ModuleName,
                Description = module.Description,
                IsActive = module.IsActive,
                CompanyId = module.CompanyId,
                CreatedBy = module.CreatedBy,
                CreatedAt = module.CreatedAt,
                UpdatedBy = module.UpdatedBy,
                UpdatedAt = module.UpdatedAt
            };
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new ModuleSoftwareException("User session is invalid.");

            return userId;
        }

        private int? GetCurrentCompanyId()
        {
            return _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
        }
    }
}
