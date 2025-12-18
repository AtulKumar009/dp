using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Leave_Policy;
using HIT.Common.DTOs.Leave_Policy;
using HIT.DAL.Interfaces.Leave_Policy;
using HIT.DAL.Models.Leave_Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Leave_Policy
{
    public class LeavePolicyService : ILeavePolicyService
    {
        private readonly ILeavePolicyRepository _leavePolicyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<LeavePolicyService> _logger;

        public LeavePolicyService(
            ILeavePolicyRepository leavePolicyRepository,
            IHttpContextAccessor httpContextAccessor,
            ILogger<LeavePolicyService> logger)
        {
            _leavePolicyRepository = leavePolicyRepository;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // -----------------------
        // CREATE
        // -----------------------
        public async Task<LeavePolicyResponse> CreateLeavePolicyAsync(LeavePolicyCreateRequest request)
        {
            if (request == null)
                throw new ModuleSoftwareException("Leave policy request cannot be null.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            try
            {
                var entity = MapToEntity(request, companyId, userId);
                entity.LeavePolicyId = await _leavePolicyRepository.CreateAsync(entity);
                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating leave policy for Company {CompanyId}.", companyId);
                throw new ModuleSoftwareException("Error creating leave policy.", ex);
            }
        }

        // -----------------------
        // GET BY ID
        // -----------------------
        public async Task<LeavePolicyResponse?> GetLeavePolicyByIdAsync(int leavePolicyId)
        {
            int companyId = GetCurrentCompanyId();

            try
            {
                var entity = await _leavePolicyRepository.GetByIdAsync(leavePolicyId, companyId);
                if (entity == null) return null;

                return MapToResponse(entity); // Use the same private mapper we created earlier
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching leave policy ID {LeavePolicyId} for Company {CompanyId}.", leavePolicyId, companyId);
                throw new ModuleSoftwareException("Error retrieving leave policy.", ex);
            }
        }

        // -----------------------
        // GET ALL BY COMPANY
        // -----------------------
        public async Task<List<LeavePolicyResponse>> GetAllLeavePoliciesAsync()
        {
            int companyId = GetCurrentCompanyId();

            try
            {
                var entities = await _leavePolicyRepository.GetAllByCompanyAsync(companyId);
                return entities.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching leave policies for Company {CompanyId}.", companyId);
                throw new ModuleSoftwareException("Error retrieving leave policies.", ex);
            }
        }

        // -----------------------
        // UPDATE
        // -----------------------
        public async Task<LeavePolicyResponse> UpdateLeavePolicyAsync(int leavePolicyId, LeavePolicyCreateRequest request)
        {
            if (request == null)
                throw new ModuleSoftwareException("Leave policy update request cannot be null.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            try
            {
                // Fetch existing policy
                var existingPolicy = await _leavePolicyRepository.GetByIdAsync(leavePolicyId, companyId);
                if (existingPolicy == null)
                    throw new ModuleSoftwareException($"Leave policy with ID {leavePolicyId} does not exist.");

                // Map request to entity and preserve existing ID & audit
                var entity = MapToEntity(request, companyId, existingPolicy.CreatedBy ?? userId);
                entity.LeavePolicyId = leavePolicyId;
                entity.CreatedOn = existingPolicy.CreatedOn;
                entity.UpdatedBy = userId;
                entity.UpdatedOn = DateTime.UtcNow;

                // Update in DB
                bool updated = await _leavePolicyRepository.UpdateAsync(entity);
                if (!updated)
                    throw new ModuleSoftwareException("Failed to update leave policy.");

                // Return mapped response
                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating leave policy ID {LeavePolicyId} for Company {CompanyId}.", leavePolicyId, companyId);
                throw new ModuleSoftwareException("Error updating leave policy.", ex);
            }
        }

        // -----------------------
        // ACTIVATE / DEACTIVATE
        // -----------------------
        public async Task<bool> UpdateLeavePolicyStatusAsync(int leavePolicyId, bool isActive)
        {
            int userId = GetCurrentUserId();

            try
            {
                return await _leavePolicyRepository.UpdateStatusAsync(leavePolicyId, isActive, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating status for leave policy ID {LeavePolicyId}.", leavePolicyId);
                throw new ModuleSoftwareException("Error updating leave policy status.", ex);
            }
        }

        // -----------------------
        // HELPER METHODS
        // -----------------------
        private int GetCurrentUserId()
        {
            try
            {
                var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrWhiteSpace(userIdClaim))
                    throw new ModuleSoftwareException("User context missing.");

                return int.Parse(userIdClaim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get current user ID from HTTP context.");
                throw new ModuleSoftwareException("Error retrieving current user ID.", ex);
            }
        }

        private int GetCurrentCompanyId()
        {
            try
            {
                var companyIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("CompanyId")?.Value;
                if (string.IsNullOrWhiteSpace(companyIdClaim))
                    throw new ModuleSoftwareException("Company context missing.");

                return int.Parse(companyIdClaim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get current company ID from HTTP context.");
                throw new ModuleSoftwareException("Error retrieving current company ID.", ex);
            }
        }






        private LeavePolicyMaster MapToEntity(LeavePolicyCreateRequest request, int companyId, int userId)
        {
            try
            {
                return new LeavePolicyMaster
                {
                    CompanyId = companyId,
                    PolicyName = request.PolicyName,
                    Description = request.Description,
                    EffectiveFrom = request.EffectiveFrom,
                    EffectiveTo = request.EffectiveTo,
                    IsActive = request.IsActive,

                    ApplicableLeaveTypeIdsJson = JsonSerializer.Serialize(request.ApplicableLeaveTypeIds),
                    ApplicableHolidayListIdsJson = JsonSerializer.Serialize(request.ApplicableHolidayListIds),
                    ApplicableWeekendPolicyIdsJson = JsonSerializer.Serialize(request.ApplicableWeekendPolicyIds),
                    ApplicableDepartmentIdsJson = JsonSerializer.Serialize(request.ApplicableDepartmentIds),
                    ApplicableDesignationIdsJson = JsonSerializer.Serialize(request.ApplicableDesignationIds),
                    ApplicableGradeIdsJson = JsonSerializer.Serialize(request.ApplicableGradeIds),
                    ApplicableRoleIdsJson = JsonSerializer.Serialize(request.ApplicableRoleIds),
                    ApplicableWorkLocationIdsJson = JsonSerializer.Serialize(request.ApplicableWorkLocationIds),
                    ApplicableShiftIdsJson = JsonSerializer.Serialize(request.ApplicableShiftIds),
                    ApplicableEmploymentTypeIdsJson = JsonSerializer.Serialize(request.ApplicableEmploymentTypeIds),

                    AllowBackdatedLeave = request.AllowBackdatedLeave,
                    BackdatedLimitInDays = request.BackdatedLimitInDays,
                    AllowFutureDatedLeave = request.AllowFutureDatedLeave,
                    FutureDatedLimitInDays = request.FutureDatedLimitInDays,
                    MinNoticePeriodInDays = request.MinNoticePeriodInDays,
                    MaxDaysPerApplication = request.MaxDaysPerApplication,
                    MinDaysPerApplication = request.MinDaysPerApplication,
                    AllowMixedLeaveTypesInSingleApplication = request.AllowMixedLeaveTypesInSingleApplication,
                    IncludeHolidaysInLeaveCount = request.IncludeHolidaysInLeaveCount,
                    IncludeWeekendsInLeaveCount = request.IncludeWeekendsInLeaveCount,
                    AllowLeaveDuringNoticePeriod = request.AllowLeaveDuringNoticePeriod,
                    BlockLeaveIfAttendanceMissing = request.BlockLeaveIfAttendanceMissing,
                    MinServiceMonthsRequired = request.MinServiceMonthsRequired,

                    AllowHalfDayLeave = request.AllowHalfDayLeave,
                    HalfDayCutoffTime = request.HalfDayCutoffTime,

                    DocumentRequiredAfterDays = request.DocumentRequiredAfterDays,
                    RequireDocumentForHalfDay = request.RequireDocumentForHalfDay,
                    RequireDocumentForLOP = request.RequireDocumentForLOP,

                    AutoDeductForUnapprovedAbsence = request.AutoDeductForUnapprovedAbsence,
                    AutoDeductPriorityJson = JsonSerializer.Serialize(request.AutoDeductPriority),
                    AutoConvertExcessLeaveToLOP = request.AutoConvertExcessLeaveToLOP,

                    CompOffEnabled = request.CompOffEnabled,
                    CompOffExpiryInDays = request.CompOffExpiryInDays,
                    AllowCompOffOnHoliday = request.AllowCompOffOnHoliday,
                    AllowCompOffOnWeekend = request.AllowCompOffOnWeekend,

                    RulesJson = request.RulesJson,

                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error mapping LeavePolicyCreateRequest to LeavePolicyMaster for CompanyId {CompanyId}.", companyId);
                throw new ModuleSoftwareException("Failed to map leave policy request to entity.", ex);
            }
        }


        private LeavePolicyResponse MapToResponse(LeavePolicyMaster entity)
        {
            try
            {
                return new LeavePolicyResponse
                {
                    LeavePolicyId = entity.LeavePolicyId,
                    CompanyId = entity.CompanyId,
                    PolicyName = entity.PolicyName,
                    Description = entity.Description,
                    EffectiveFrom = entity.EffectiveFrom,
                    EffectiveTo = entity.EffectiveTo,
                    IsActive = entity.IsActive,

                    ApplicableLeaveTypeIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableLeaveTypeIdsJson) ?? new(),
                    ApplicableHolidayListIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableHolidayListIdsJson) ?? new(),
                    ApplicableWeekendPolicyIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableWeekendPolicyIdsJson) ?? new(),
                    ApplicableDepartmentIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableDepartmentIdsJson) ?? new(),
                    ApplicableDesignationIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableDesignationIdsJson) ?? new(),
                    ApplicableGradeIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableGradeIdsJson) ?? new(),
                    ApplicableRoleIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableRoleIdsJson) ?? new(),
                    ApplicableWorkLocationIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableWorkLocationIdsJson) ?? new(),
                    ApplicableShiftIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableShiftIdsJson) ?? new(),
                    ApplicableEmploymentTypeIds = JsonSerializer.Deserialize<List<int>>(entity.ApplicableEmploymentTypeIdsJson) ?? new(),

                    AllowBackdatedLeave = entity.AllowBackdatedLeave,
                    BackdatedLimitInDays = entity.BackdatedLimitInDays,
                    AllowFutureDatedLeave = entity.AllowFutureDatedLeave,
                    FutureDatedLimitInDays = entity.FutureDatedLimitInDays,
                    MinNoticePeriodInDays = entity.MinNoticePeriodInDays,
                    MaxDaysPerApplication = entity.MaxDaysPerApplication,
                    MinDaysPerApplication = entity.MinDaysPerApplication,
                    AllowMixedLeaveTypesInSingleApplication = entity.AllowMixedLeaveTypesInSingleApplication,
                    IncludeHolidaysInLeaveCount = entity.IncludeHolidaysInLeaveCount,
                    IncludeWeekendsInLeaveCount = entity.IncludeWeekendsInLeaveCount,
                    AllowLeaveDuringNoticePeriod = entity.AllowLeaveDuringNoticePeriod,
                    BlockLeaveIfAttendanceMissing = entity.BlockLeaveIfAttendanceMissing,
                    MinServiceMonthsRequired = entity.MinServiceMonthsRequired,

                    AllowHalfDayLeave = entity.AllowHalfDayLeave,
                    HalfDayCutoffTime = entity.HalfDayCutoffTime,

                    DocumentRequiredAfterDays = entity.DocumentRequiredAfterDays,
                    RequireDocumentForHalfDay = entity.RequireDocumentForHalfDay,
                    RequireDocumentForLOP = entity.RequireDocumentForLOP,

                    AutoDeductForUnapprovedAbsence = entity.AutoDeductForUnapprovedAbsence,
                    AutoDeductPriority = JsonSerializer.Deserialize<List<string>>(entity.AutoDeductPriorityJson) ?? new(),
                    AutoConvertExcessLeaveToLOP = entity.AutoConvertExcessLeaveToLOP,

                    CompOffEnabled = entity.CompOffEnabled,
                    CompOffExpiryInDays = entity.CompOffExpiryInDays,
                    AllowCompOffOnHoliday = entity.AllowCompOffOnHoliday,
                    AllowCompOffOnWeekend = entity.AllowCompOffOnWeekend,

                    RulesJson = entity.RulesJson,

                    CreatedBy = entity.CreatedBy,
                    CreatedOn = entity.CreatedOn,
                    UpdatedBy = entity.UpdatedBy,
                    UpdatedOn = entity.UpdatedOn
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error mapping LeavePolicyMaster to LeavePolicyResponse for LeavePolicyId {LeavePolicyId}, CompanyId {CompanyId}.", entity.LeavePolicyId, entity.CompanyId);
                throw new ModuleSoftwareException("Failed to map leave policy entity to response.", ex);
            }
        }

    }
}
