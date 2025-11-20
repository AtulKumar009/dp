using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Work_Type
{
    public class WorkNatureMasterService : IWorkNatureMasterService
    {
        private readonly IWorkNatureMasterRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public WorkNatureMasterService(
            IWorkNatureMasterRepository repository,
              ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<WorkNatureMasterResponse> CreateWorkNatureAsync(WorkNatureMasterRequest dto)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();
            var workNature = new WorkNatureMaster
            {
                WorkNatureName = dto.WorkNatureName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = companyId,
            };
            var newId = await _repository.CreateWorkNatureAsync(workNature);

            return new WorkNatureMasterResponse
            {
                WorkNatureId = newId,
                WorkNatureName = workNature.WorkNatureName,
                Description = workNature.Description,
                IsActive = workNature.IsActive,
                CreatedBy = workNature.CreatedBy,
                CreatedAt = workNature.CreatedAt,
                CompanyId=workNature.CompanyId,
            };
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

        public async Task<IEnumerable<WorkNatureMasterResponse>> GetAllWorkNaturesAsync()
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();
            var workNatures = await _repository.GetAllWorkNaturesAsync( companyId);
            return workNatures.Select(w => new WorkNatureMasterResponse
            {
                WorkNatureId = w.WorkNatureId,
                WorkNatureName = w.WorkNatureName,
                Description = w.Description,
                IsActive = w.IsActive,
                CreatedBy = w.CreatedBy,
                CreatedAt = w.CreatedAt,
                UpdatedBy = w.UpdatedBy,
                CompanyId = companyId,
                UpdatedAt = w.UpdatedAt
            });
        }

        public async Task<WorkNatureMasterResponse?> GetWorkNatureByIdAsync(int id)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();
            var workNature = await _repository.GetWorkNatureByIdAsync(id , companyId);
            if (workNature == null) return null;

            return new WorkNatureMasterResponse
            {
                WorkNatureId = workNature.WorkNatureId,
                WorkNatureName = workNature.WorkNatureName,
                Description = workNature.Description,
                IsActive = workNature.IsActive,
                CreatedBy = workNature.CreatedBy,
                CreatedAt = workNature.CreatedAt,
                UpdatedBy = workNature.UpdatedBy,
                UpdatedAt = workNature.UpdatedAt,
                CompanyId=workNature.CompanyId
            };
        }

        public async Task<bool> UpdateWorkNatureAsync(int id, WorkNatureMasterRequest dto)
        {
            var workNature = new WorkNatureMaster
            {
                WorkNatureId = id,
                WorkNatureName = dto.WorkNatureName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                UpdatedBy = GetCurrentUserId(),
                UpdatedAt = DateTime.UtcNow
            };
            return await _repository.UpdateWorkNatureAsync(workNature);
        }
    }
}
