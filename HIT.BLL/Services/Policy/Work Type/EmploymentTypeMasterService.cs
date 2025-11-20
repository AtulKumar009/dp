using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using Microsoft.AspNetCore.Http;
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
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public EmploymentTypeMasterService(
            IEmploymentTypeMasterRepository repository,
             ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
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
                CreatedBy = model.CreatedBy,
                CreatedAt = model.CreatedAt,
                CompanyId=model.CompanyId
            };
        }

        public async Task<IEnumerable<EmploymentTypeMasterResponse>> GetAllEmploymentTypesAsync()
        {
            int companyId = GetCurrentCompanyId();
            var list = await _repository.GetAllEmploymentTypesAsync(companyId);
            return list.Select(e => new EmploymentTypeMasterResponse
            {
                EmploymentTypeId = e.EmploymentTypeId,
                EmploymentTypeName = e.EmploymentTypeName,
                Description = e.Description,
                IsActive = e.IsActive,
                CreatedBy = e.CreatedBy,
                CreatedAt = e.CreatedAt,
                UpdatedBy = e.UpdatedBy,
                UpdatedAt = e.UpdatedAt,
                CompanyId=e.CompanyId
            });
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
                CreatedBy = model.CreatedBy,
                CreatedAt = model.CreatedAt,
                UpdatedBy = model.UpdatedBy,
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
