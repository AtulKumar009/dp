using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.Common.DTOs.Policy.LatePolicy;
using HIT.Common.Exceptions;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.LatePolicy;
using HIT.DAL.Models.Policy.Attendance;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.LatePolicy
{
    public class LatePolicyService : ILatePolicyService
    {
        private readonly ILatePolicyRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<LatePolicyService> _logger;

        public LatePolicyService(
            ILatePolicyRepository repository,
            ITokenHelper tokenHelper,
            ILogger<LatePolicyService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        // -----------------------------------------------------
        // CREATE
        // -----------------------------------------------------
        public async Task<LatePolicyMasterResponse> CreateLatePolicyAsync(LatePolicyMasterRequest latePolicy)
        {
            try
            {
                if (latePolicy == null)
                    throw new UserFriendlyException("Invalid request. Please fill all required fields.");

                int companyId = GetCurrentCompanyId();
                int createdBy = GetCurrentUserId();

                var model = new LatePolicyMaster
                {
                    PolicyName = latePolicy.PolicyName,
                    Description = latePolicy.Description,
                    EffectiveFrom = latePolicy.EffectiveFrom,
                    EffectiveTo = latePolicy.EffectiveTo,
                    IsActive = latePolicy.IsActive,
                    GraceMinutesPerDay = latePolicy.GraceMinutesPerDay,
                    MaxGraceOccurrences = latePolicy.MaxGraceOccurrences,
                    LateThresholdMinutes = latePolicy.LateThresholdMinutes,
                    MaxLateAllowedPerMonth = latePolicy.MaxLateAllowedPerMonth,
                    DeductHalfDay = latePolicy.DeductHalfDay,
                    DeductFullDay = latePolicy.DeductFullDay,
                    DeductionAmount = latePolicy.DeductionAmount,
                    DeductionType = latePolicy.DeductionType,
                    AutoAdjustWithLeave = latePolicy.AutoAdjustWithLeave,
                    AllowCompOffAdjustment = latePolicy.AllowCompOffAdjustment,
                    LeaveAdjustmentPriority = latePolicy.LeaveAdjustmentPriority,
                    EscalationLevel = latePolicy.EscalationLevel,
                    NotifyManager = latePolicy.NotifyManager,
                    NotifyHR = latePolicy.NotifyHR,
                    NotifyPayroll = latePolicy.NotifyPayroll,
                    AllowWorkFromHomeAdjustment = latePolicy.AllowWorkFromHomeAdjustment,
                    AllowShiftSwap = latePolicy.AllowShiftSwap,
                    CompanyId = companyId,
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.Now,
                    WorkTypes = latePolicy.WorkTypeIds?.Select(id => new LatePolicyWorkType { WorkTypeId = id }).ToList(),
                    Shifts = latePolicy.ShiftIds?.Select(id => new LatePolicyShift { ShiftId = id }).ToList(),
                    Departments = latePolicy.DepartmentIds?.Select(id => new LatePolicyDepartment { DepartmentId = id }).ToList(),
                    Locations = latePolicy.LocationIds?.Select(id => new LatePolicyLocation { WorkLocationId = id }).ToList()
                };

                var newPolicyId = await _repository.CreateLatePolicyAsync(model);

                return new LatePolicyMasterResponse
                {
                    LatePolicyId = newPolicyId,
                    PolicyName = latePolicy.PolicyName,
                    Description = latePolicy.Description,
                    IsActive = latePolicy.IsActive,
                    EffectiveFrom = latePolicy.EffectiveFrom,
                    EffectiveTo = latePolicy.EffectiveTo,
                    GraceMinutesPerDay = latePolicy.GraceMinutesPerDay,
                    MaxGraceOccurrences = latePolicy.MaxGraceOccurrences,
                    LateThresholdMinutes = latePolicy.LateThresholdMinutes,
                    MaxLateAllowedPerMonth = latePolicy.MaxLateAllowedPerMonth
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating late policy");

                throw new UserFriendlyException(
                    "We couldn't create the late policy. Please check the details and try again.",
                    500
                );
            }
        }

        // -----------------------------------------------------
        // GET BY ID
        // -----------------------------------------------------
        public async Task<LatePolicyMasterResponse?> GetLatePolicyByIdAsync(int policyId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var policy = await _repository.GetLatePolicyByIdAsync(policyId, companyId);

                if (policy == null)
                    throw new UserFriendlyException("Late policy not found.");

                return MapToResponse(policy);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching late policy by ID {PolicyId}", policyId);
                throw new UserFriendlyException("Unable to load late policy details. Please try again later.");
            }
        }
        public async Task<LatePolicyMasterResponse?> GetLatePolicyByIdAsync(int latePolicyId, DateTime attendanceDate)
        {
            try
            {
                var policy = await _repository.GetActiveLatePolicyByIdAsync(latePolicyId, attendanceDate);
                return policy == null ? null : MapToResponse(policy);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching late policy by Id {LatePolicyId} on {Date}", latePolicyId, attendanceDate);
                throw;
            }
        }
        // -----------------------------------------------------
        // GET FOR EMPLOYEE
        // -----------------------------------------------------
        public async Task<LatePolicyMasterResponse?> GetLatePolicyForEmployeeAsync(int employeeId, DateTime attendanceDate)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var policy = await _repository.GetActiveLatePolicyForEmployeeAsync(employeeId, attendanceDate, companyId);

                if (policy == null)
                {
                    _logger.LogWarning("GetLatePolicyForEmployeeAsync returned null | Emp={Emp}, Date={Date}, Company={Company}",
                        employeeId, attendanceDate, companyId);
                    return null;
                }

                return MapToResponse(policy);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching late policy for Employee={Emp} on {Date}", employeeId, attendanceDate);
                throw new UserFriendlyException(
                    "We couldn’t fetch employee late policy right now. Try again in a moment."
                );
            }
        }

        // -----------------------------------------------------
        // GET ALL
        // -----------------------------------------------------
        public async Task<IEnumerable<LatePolicyMasterResponse>> GetAllLatePoliciesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var list = await _repository.GetAllLatePoliciesWithDetailsAsync(companyId);

                return list.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load late policies.");

                throw new UserFriendlyException(
                    "We couldn’t fetch late policy details right now. Please retry after a moment."
                );
            }
        }

        // -----------------------------------------------------
        // UPDATE
        // -----------------------------------------------------
        public async Task<bool> UpdateLatePolicyAsync(int policyId, LatePolicyMasterRequest updatedPolicy)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int updatedBy = GetCurrentUserId();

                var latePolicy = new LatePolicyMaster
                {
                    LatePolicyId = policyId,
                    PolicyName = updatedPolicy.PolicyName,
                    Description = updatedPolicy.Description,
                    EffectiveFrom = updatedPolicy.EffectiveFrom,
                    EffectiveTo = updatedPolicy.EffectiveTo ?? DateTime.MaxValue,
                    IsActive = updatedPolicy.IsActive,
                    GraceMinutesPerDay = updatedPolicy.GraceMinutesPerDay,
                    MaxGraceOccurrences = updatedPolicy.MaxGraceOccurrences,
                    LateThresholdMinutes = updatedPolicy.LateThresholdMinutes,
                    MaxLateAllowedPerMonth = updatedPolicy.MaxLateAllowedPerMonth,
                    DeductHalfDay = updatedPolicy.DeductHalfDay,
                    DeductFullDay = updatedPolicy.DeductFullDay,
                    DeductionAmount = updatedPolicy.DeductionAmount,
                    DeductionType = updatedPolicy.DeductionType,
                    AutoAdjustWithLeave = updatedPolicy.AutoAdjustWithLeave,
                    AllowCompOffAdjustment = updatedPolicy.AllowCompOffAdjustment,
                    LeaveAdjustmentPriority = updatedPolicy.LeaveAdjustmentPriority,
                    EscalationLevel = updatedPolicy.EscalationLevel,
                    NotifyManager = updatedPolicy.NotifyManager,
                    NotifyHR = updatedPolicy.NotifyHR,
                    NotifyPayroll = updatedPolicy.NotifyPayroll,
                    AllowWorkFromHomeAdjustment = updatedPolicy.AllowWorkFromHomeAdjustment,
                    AllowShiftSwap = updatedPolicy.AllowShiftSwap,
                    WorkTypes = updatedPolicy.WorkTypeIds.Select(id => new LatePolicyWorkType { WorkTypeId = id }).ToList(),
                    Shifts = updatedPolicy.ShiftIds.Select(id => new LatePolicyShift { ShiftId = id }).ToList(),
                    Departments = updatedPolicy.DepartmentIds.Select(id => new LatePolicyDepartment { DepartmentId = id }).ToList(),
                    Locations = updatedPolicy.LocationIds.Select(id => new LatePolicyLocation { WorkLocationId = id }).ToList()
                };

                return await _repository.UpdateLatePolicyAsync(latePolicy, companyId, updatedBy);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating late policy {PolicyId}", policyId);
                throw new UserFriendlyException(
                    "Couldn’t update the policy right now. Please try again later.",
                    500
                );
            }
        }

        // -----------------------------------------------------
        // DELETE
        // -----------------------------------------------------
        public async Task<bool> DeleteLatePolicyAsync(int policyId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                return await _repository.DeleteLatePolicyAsync(policyId, companyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting late policy {PolicyId}", policyId);
                throw new UserFriendlyException("Unable to delete policy at this moment.");
            }
        }

        // -----------------------------------------------------
        // TOGGLE ACTIVE
        // -----------------------------------------------------
        public async Task<bool> ToggleActiveStatusAsync(int policyId, bool isActive)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                return await _repository.ToggleActiveStatusAsync(policyId, isActive, companyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error toggling status for policy {PolicyId} to {Status}", policyId, isActive);

                throw new UserFriendlyException("Unable to update policy status right now.");
            }
        }


        // -----------------------------------------------------
        // PRIVATE HELPERS
        // -----------------------------------------------------
        private LatePolicyMasterResponse MapToResponse(LatePolicyMaster policy) => new()
        {
            LatePolicyId = policy.LatePolicyId,
            PolicyName = policy.PolicyName,
            Description = policy.Description,
            IsActive = policy.IsActive,

            // Validity
            EffectiveFrom = policy.EffectiveFrom,
            EffectiveTo = policy.EffectiveTo,

            // Core rules
            GraceMinutesPerDay = policy.GraceMinutesPerDay,
            MaxGraceOccurrences = policy.MaxGraceOccurrences,
            LateThresholdMinutes = policy.LateThresholdMinutes,
            MaxLateAllowedPerMonth = policy.MaxLateAllowedPerMonth,

            // Penalties (🔥 missing earlier)
            DeductHalfDay = policy.DeductHalfDay,
            DeductFullDay = policy.DeductFullDay,
            DeductionAmount = policy.DeductionAmount.HasValue
                            ? (double?)policy.DeductionAmount.Value
                            : null,
            DeductionType = policy.DeductionType,

            // Escalation
            EscalationLevel = policy.EscalationLevel,
            NotifyManager = policy.NotifyManager,
            NotifyHR = policy.NotifyHR,
            NotifyPayroll = policy.NotifyPayroll,

            // Flexibility
            AllowWorkFromHomeAdjustment = policy.AllowWorkFromHomeAdjustment,
            AllowShiftSwap = policy.AllowShiftSwap,

            // 🔗 Mapping Data
            WorkTypes = policy.WorkTypes?.Select(wt => wt.WorkTypeId.ToString()).ToList(),
            Shifts = policy.Shifts?.Select(s => s.ShiftId.ToString()).ToList(),
            Departments = policy.Departments?.Select(d => d.DepartmentId.ToString()).ToList(),
            Locations = policy.Locations?.Select(l => l.WorkLocationId.ToString()).ToList(),

            CompanyId = policy.CompanyId
        };


        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UserFriendlyException("Company context missing. Please login again.", 401);

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UserFriendlyException("User session invalid. Please login again.", 401);

            return userId;
        }
    }
}
