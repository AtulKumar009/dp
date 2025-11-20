using HIT.BLL.Interfaces.PunchType;
using HIT.Common.DTOs.PunchType;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.PunchType;
using HIT.DAL.Models.PunchTypeMaster;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.PunchType
{
    public class PunchTypeService : IPunchTypeService
    {
        private readonly IPunchTypeRepository _punchTypeRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<PunchTypeService> _logger;

        public PunchTypeService(
            IPunchTypeRepository punchTypeRepository,
            ITokenHelper tokenHelper,
              ILogger<PunchTypeService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _punchTypeRepository = punchTypeRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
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

        // ---------------------------
        // Get All Punch Types
        // ---------------------------
        public async Task<List<PunchTypeMasterResponse>> GetAllPunchTypes()
        {
            int companyId = GetCurrentCompanyId();
            try
            {
                var punchTypeList = await _punchTypeRepository.GetAllPunchTypesAsync(companyId);

                return punchTypeList.Select(e => new PunchTypeMasterResponse
                {
                    PunchTypeId = e.PunchTypeId,
                    CompanyId = e.CompanyId,
                    Code = e.Code,
                    Name = e.Name,
                    Category = e.Category,
                    IsActive = e.IsActive,
                    CreatedOn = e.CreatedOn,
                    CreatedBy = e.CreatedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching PunchTypes for CompanyId: {companyId}", ex);
            }
        }

        // ---------------------------
        // Get Punch Type By Id
        // ---------------------------
        public async Task<List<PunchTypeMasterResponse?>> GetPunchTypesById(int punchId)
        {
            int companyId = GetCurrentCompanyId();
            try
            {
                var punchType = await _punchTypeRepository.GetPunchTypeByIdAsync(punchId, companyId);

                if (punchType == null) return new List<PunchTypeMasterResponse?>();

                return new List<PunchTypeMasterResponse?>
                {
                    new PunchTypeMasterResponse
                    {
                        PunchTypeId = punchType.PunchTypeId,
                        CompanyId = punchType.CompanyId,
                        Code = punchType.Code,
                        Name = punchType.Name,
                        Category = punchType.Category,
                        IsActive = punchType.IsActive,
                        CreatedOn = punchType.CreatedOn,
                        CreatedBy=punchType.CreatedBy
                    }
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching PunchTypeId: {punchId} for CompanyId: {companyId}", ex);
            }
        }

        // ---------------------------
        // Create Punch Type
        // ---------------------------
        public async Task<PunchTypeMasterResponse> CreatePunchType(PunchTypeMasterRequest request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            try
            {
                var entity = new PunchTypeMaster
                {
                    CompanyId = companyId,
                    Code = request.Code,
                    Name = request.Name,
                    Category = request.Category,
                    IsActive = request.IsActive,
                    CreatedOn = DateTime.UtcNow,
                   CreatedBy= userId
                };

                var newId = await _punchTypeRepository.CreatePunchTypeAsync(entity);
                entity.PunchTypeId = newId;

                return new PunchTypeMasterResponse
                {
                    PunchTypeId = entity.PunchTypeId,
                    CompanyId = entity.CompanyId,
                    Code = entity.Code,
                    Name = entity.Name,
                    Category = entity.Category,
                    IsActive = entity.IsActive,
                    CreatedOn = entity.CreatedOn,
                    CreatedBy = entity.CreatedBy
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PunchType for CompanyId {CompanyId}", companyId);
                throw new ApplicationException($"Error creating PunchType for CompanyId: {companyId}. {ex.Message}", ex);
            }
        }
    }
}
