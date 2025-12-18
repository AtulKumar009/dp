using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Work_Type
{
    public class EmploymentTypeMasterService : IEmploymentTypeMasterService
    {
        private readonly IEmploymentTypeMasterRepository _repository;
        private readonly ILogger<EmploymentTypeMasterService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public EmploymentTypeMasterService(
            IEmploymentTypeMasterRepository repository,
            ILogger<EmploymentTypeMasterService> logger,
             ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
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
        public async Task<EmploymentTypeMasterResponse> CreateEmploymentTypeAsync(EmploymentTypeMasterRequest dto)
        {
            int companyId = GetCurrentCompanyId();
           
            int userId = GetCurrentUserId();
            var model = new EmploymentTypeMaster
            {
                EmploymentTypeName = dto.EmploymentTypeName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = companyId,
            };

            var newId = await _repository.CreateEmploymentTypeAsync(model);
            return new EmploymentTypeMasterResponse
            {
                EmploymentTypeId = newId,
                EmploymentTypeName = model.EmploymentTypeName,
                Description = model.Description,
                IsActive = model.IsActive,
                CreatedBy = (int)model.CreatedBy,
                CreatedAt = model.CreatedAt,
                CompanyId=model.CompanyId
            };
        }

        public async Task<IEnumerable<EmploymentTypeMasterResponse>> GetAllEmploymentTypesAsync()
        {
            int companyId = GetCurrentCompanyId();
            _logger.LogInformation("Fetching all employment types for CompanyId={CompanyId}", companyId);

            try
            {
                var list = await _repository.GetAllEmploymentTypesAsync(companyId);

                if (list == null || !list.Any())
                {
                    _logger.LogWarning("No employment types found for CompanyId={CompanyId}", companyId);
                    return Enumerable.Empty<EmploymentTypeMasterResponse>();
                }

                var response = list.Select(e => new EmploymentTypeMasterResponse
                {
                    EmploymentTypeId = e.EmploymentTypeId,
                    EmploymentTypeName = e.EmploymentTypeName ?? string.Empty,
                    Description = e.Description ?? string.Empty,
                    IsActive = e.IsActive,
                    CreatedBy = e.CreatedBy ?? 0,      // safely handle null
                    CreatedAt = e.CreatedAt,
                    UpdatedBy = e.UpdatedBy ?? 0,      // safely handle null
                    UpdatedAt = e.UpdatedAt,
                    CompanyId = e.CompanyId
                }).ToList();

                _logger.LogInformation("Fetched {Count} employment types for CompanyId={CompanyId}", response.Count, companyId);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employment types for CompanyId={CompanyId}", companyId);
                throw new Exception("Error fetching employment types: " + ex.Message, ex);
            }
        }

        public async Task<EmploymentTypeMasterResponse?> GetEmploymentTypeByIdAsync(int id)
        {
            int companyId = GetCurrentCompanyId();

            var model = await _repository.GetEmploymentTypeByIdAsync(id , companyId);
            if (model == null) return null;

            return new EmploymentTypeMasterResponse
            {
                EmploymentTypeId = model.EmploymentTypeId,
                EmploymentTypeName = model.EmploymentTypeName,
                Description = model.Description,
                IsActive = model.IsActive,
                CreatedBy = (int)model.CreatedBy,
                CreatedAt = model.CreatedAt,
                UpdatedBy = (int)model.UpdatedBy,
                UpdatedAt = model.UpdatedAt,
                CompanyId = model.CompanyId
            };
        }

        public async Task<bool> UpdateEmploymentTypeAsync(int id, EmploymentTypeMasterRequest dto)
        {
            var model = new EmploymentTypeMaster
            {
                EmploymentTypeId = id,
                EmploymentTypeName = dto.EmploymentTypeName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                UpdatedBy = GetCurrentUserId(),
                UpdatedAt = DateTime.UtcNow
            };
            return await _repository.UpdateEmploymentTypeAsync(model);
        }
    }
}
