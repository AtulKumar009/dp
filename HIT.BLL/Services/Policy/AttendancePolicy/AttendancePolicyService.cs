using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.Exceptions;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.AttendancePolicy
{
    public class AttendancePolicyService : IAttendancePolicyService
    {
        private readonly IAttendancePolicyRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<AttendancePolicyService> _logger;

        public AttendancePolicyService(
            IAttendancePolicyRepository repository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<AttendancePolicyService> logger)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
        }
        #region 🔧 Update Attendance Policy
        public async Task<bool> UpdateAttendancePolicyAsync(AttendancePolicyUpdateRequest dto, int attendancePolicyId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                _logger.LogInformation(
                    "🛠 Starting update for AttendancePolicyId={PolicyId}, CompanyId={CompanyId}",
                    attendancePolicyId, companyId);

                if (dto == null)
                {
                    _logger.LogWarning("⚠️ Update request is null for AttendancePolicyId={PolicyId}", attendancePolicyId);
                    throw new UserFriendlyException("Invalid policy update request.");
                }

                // Fetch existing policy
                var existing = await _repository.GetAttendecPolicyByIdAsync(attendancePolicyId, companyId);

                if (existing == null)
                {
                    _logger.LogWarning(
                        "⚠️ No Attendance Policy found for update | PolicyId={PolicyId}, CompanyId={CompanyId}",
                        attendancePolicyId, companyId);

                    throw new UserFriendlyException("Policy not found or may have been deleted.");
                }

                _logger.LogInformation("📦 Merging updated fields with existing policy...");

                // Only update fields that the user filled; else keep existing
                existing.PolicyName = dto.PolicyName ?? existing.PolicyName;
                existing.Description = dto.Description ?? existing.Description;
                existing.IsActive = dto.IsActive ?? existing.IsActive;
                existing.EffectiveFrom = dto.EffectiveFrom ?? existing.EffectiveFrom;
                existing.EffectiveTo = dto.EffectiveTo ?? existing.EffectiveTo;
                existing.FullDayHours = dto.FullDayHours ?? existing.FullDayHours;
                existing.HalfDayHours = dto.HalfDayHours ?? existing.HalfDayHours;

                // JSON configs
                existing.AttendanceInputConfig = dto.AttendanceInputConfig ?? existing.AttendanceInputConfig;
                existing.EscalationConfig = dto.EscalationConfig ?? existing.EscalationConfig;
                existing.SalaryIntegration = dto.SalaryIntegration ?? existing.SalaryIntegration;
                existing.ExceptionHandling = dto.ExceptionHandling ?? existing.ExceptionHandling;

                // Lists (replace only if DTO contains values)
                existing.ShiftIds = dto.ShiftIds?.Any() == true ? dto.ShiftIds : existing.ShiftIds;
                existing.WorkTypeIds = dto.WorkTypeIds?.Any() == true ? dto.WorkTypeIds : existing.WorkTypeIds;
                existing.DepartmentIds = dto.DepartmentIds?.Any() == true ? dto.DepartmentIds : existing.DepartmentIds;
                existing.LocationIds = dto.LocationIds?.Any() == true ? dto.LocationIds : existing.LocationIds;
                existing.LatePolicyIds = dto.LatePolicyIds?.Any() == true ? dto.LatePolicyIds : existing.LatePolicyIds;
                existing.OTPolicyIds = dto.OTPolicyIds?.Any() == true ? dto.OTPolicyIds : existing.OTPolicyIds;
                existing.OTRateSlabIds = dto.OTRateSlabIds?.Any() == true ? dto.OTRateSlabIds : existing.OTRateSlabIds;
                existing.BonusPolicyIds = dto.BonusPolicyIds?.Any() == true ? dto.BonusPolicyIds : existing.BonusPolicyIds;
                existing.SpecialAllowancePolicyIds = dto.SpecialAllowancePolicyIds?.Any() == true ? dto.SpecialAllowancePolicyIds : existing.SpecialAllowancePolicyIds;
                existing.HolidayListIds = dto.HolidayListIds?.Any() == true ? dto.HolidayListIds : existing.HolidayListIds;
                existing.LeaveTypeIds = dto.LeaveTypeIds?.Any() == true ? dto.LeaveTypeIds : existing.LeaveTypeIds;
                existing.ComplianceIds = dto.ComplianceIds?.Any() == true ? dto.ComplianceIds : existing.ComplianceIds;
                existing.ComplianceRuleIds = dto.ComplianceRuleIds?.Any() == true ? dto.ComplianceRuleIds : existing.ComplianceRuleIds;
                existing.WeekendPolicyIds = dto.WeekendPolicyIds?.Any() == true ? dto.WeekendPolicyIds : existing.WeekendPolicyIds;

                existing.UpdatedOn = DateTime.Now;
                existing.UpdatedBy = userId;

                _logger.LogInformation("💾 Saving updated Attendance Policy to DB...");

                bool updated = await _repository.UpdateAttendancePolicyAsync(existing);

                if (!updated)
                {
                    _logger.LogWarning(
                        "⚠️ Failed to update Attendance Policy | PolicyId={PolicyId}, CompanyId={CompanyId}",
                        attendancePolicyId, companyId);

                    throw new UserFriendlyException("Unable to update policy. Please try again.");
                }

                _logger.LogInformation(
                    "✅ Successfully updated Attendance Policy | PolicyId={PolicyId}, CompanyId={CompanyId}",
                    attendancePolicyId, companyId);

                return true;
            }
            catch (UserFriendlyException)
            {
                // Already user readable – don't wrap again
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error while updating Attendance Policy | PolicyId={PolicyId}, CompanyId={CompanyId}",
                    attendancePolicyId, GetCurrentCompanyId());

                throw new UserFriendlyException(
                    "Something went wrong while updating the policy. Please try again later.",
                    500
                );
            }
        }
        #endregion


        #region 🔒 Helper Methods
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
            {
                _logger.LogError("❌ Unauthorized: Missing Company context in token.");
                throw new UnauthorizedAccessException("Company context missing");
            }
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                _logger.LogError("❌ Unauthorized: Invalid or missing User ID claim.");
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            }

            return userId;
        }
        #endregion

        #region 🧩 Employee ↔ Policy Mapping
        public async Task<List<EmployeePolicyDTO>> GetEmployeePolicyListAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("🟢 Fetching Employee-Policy list for CompanyId={CompanyId}", companyId);

                var data = await _repository.GetEmployeePolicyListAsync(companyId);

                if (data == null || !data.Any())
                {
                    _logger.LogWarning("⚠️ No Employee-Policy records found for CompanyId={CompanyId}", companyId);
                    return new List<EmployeePolicyDTO>();
                }

                var result = data.Select(x => new EmployeePolicyDTO
                {
                    EmployeeName = x.EmployeeName,
                    PolicyName = x.PolicyName
                }).ToList();

                _logger.LogInformation("✅ Successfully retrieved {Count} Employee-Policy records for CompanyId={CompanyId}", result.Count, companyId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error occurred while fetching Employee-Policy list.");
                throw;
            }
        }
        #endregion

        #region 🧱 Get All Policies by Employee
        public async Task<IEnumerable<EmployeeAttendancePolicyMapping>> GetAllPoliciesByEmployeeAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation("Fetching policies for EmployeeId={EmployeeId}, CompanyId={CompanyId}", employeeId, companyId);

                var result = await _repository.GetAllPoliciesByEmployeeAsync(companyId, employeeId);

                _logger.LogInformation("✅ Retrieved {Count} policies for EmployeeId={EmployeeId}, CompanyId={CompanyId}", result.Count(), employeeId, companyId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to get policies for EmployeeId={EmployeeId}, CompanyId={CompanyId}", employeeId, GetCurrentCompanyId());
                return new List<EmployeeAttendancePolicyMapping>();
            }
        }
        #endregion

        #region 🏗️ Create Attendance Policy
        public async Task<AttendancePolicyResponse> CreateAttendencePolicyAsync(AttendancePolicyRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Attendance policy request cannot be null.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            try
            {
                // -------------------
                // Validation
                // -------------------
                var validationErrors = new List<string>();

                if (string.IsNullOrWhiteSpace(dto.PolicyName))
                    validationErrors.Add("PolicyName is required.");

                if (dto.EffectiveFrom == default)
                    validationErrors.Add("EffectiveFrom date is required.");

                if (dto.EffectiveTo == default)
                    validationErrors.Add("EffectiveTo date is required.");

                if (dto.EffectiveTo != default && dto.EffectiveFrom != default && dto.EffectiveFrom > dto.EffectiveTo)
                    validationErrors.Add("EffectiveFrom date cannot be after EffectiveTo date.");

                if (dto.FullDayHours <= 0)
                    validationErrors.Add("FullDayHours must be greater than 0.");

                if (dto.HalfDayHours <= 0)
                    validationErrors.Add("HalfDayHours must be greater than 0.");

                if (validationErrors.Any())
                    throw new ArgumentException("Validation failed: " + string.Join(" | ", validationErrors));

                var existingPolicies = await _repository.GetAllAttendancePoliciesAsync(companyId);

                bool conflict = existingPolicies.Any(p =>
                    (dto.EffectiveFrom <= p.EffectiveTo && dto.EffectiveTo >= p.EffectiveFrom)
                    && p.PolicyName.Equals(dto.PolicyName, StringComparison.OrdinalIgnoreCase)
                );

                if (conflict)
                {
                    _logger.LogWarning(
                        "Policy already exists: {PolicyName} for CompanyId={CompanyId}, Date Range: {From}-{To}",
                        dto.PolicyName, companyId, dto.EffectiveFrom.ToShortDateString(), dto.EffectiveTo.ToShortDateString()
                    );

                    throw new UserFriendlyException(
                        $"An attendance policy named '{dto.PolicyName}' already exists for the selected date range ({dto.EffectiveFrom:yyyy-MM-dd} to {dto.EffectiveTo:yyyy-MM-dd})."
                    );
                }

                // -------------------
                // Map to model
                // -------------------
                var model = new AttendancePolicyMaster
                {
                    PolicyName = dto.PolicyName,
                    Description = dto.Description,
                    IsActive = dto.IsActive,
                    CreatedBy = userId,
                    CompanyId = companyId,
                    CreatedOn = DateTime.Now,
                    EffectiveFrom = dto.EffectiveFrom,
                    EffectiveTo = dto.EffectiveTo,
                    FullDayHours = dto.FullDayHours,
                    HalfDayHours = dto.HalfDayHours,

                    AttendanceInputConfig = dto.AttendanceInputConfig ?? new AttendanceInputConfig(),
                    EscalationConfig = dto.EscalationConfig ?? new EscalationConfig(),
                    SalaryIntegration = dto.SalaryIntegration ?? new SalaryIntegrationConfig(),
                    ExceptionHandling = dto.ExceptionHandling ?? new ExceptionHandlingConfig(),
                    ShiftIds = dto.ShiftIds ?? new(),
                    WorkTypeIds = dto.WorkTypeIds ?? new(),
                    DepartmentIds = dto.DepartmentIds ?? new(),
                    LocationIds = dto.LocationIds ?? new(),
                    LatePolicyIds = dto.LatePolicyIds ?? new(),
                    OTPolicyIds = dto.OTPolicyIds ?? new(),
                    OTRateSlabIds = dto.OTRateSlabIds ?? new(),
                    BonusPolicyIds = dto.BonusPolicyIds ?? new(),
                    SpecialAllowancePolicyIds = dto.SpecialAllowancePolicyIds ?? new(),
                    HolidayListIds = dto.HolidayListIds ?? new(),
                    LeaveTypeIds = dto.LeaveTypeIds ?? new(),
                    ComplianceIds = dto.ComplianceIds ?? new(),
                    ComplianceRuleIds = dto.ComplianceRuleIds ?? new(),
                    WeekendPolicyIds = dto.WeekendPolicyIds ?? new(),
                    WeekendPolicyMappingIds = dto.WeekendPolicyMappingIds ?? new(),
                    AdditionalMetadataJson = JsonConvert.SerializeObject(dto.ExtendedRules ?? new AttendancePolicyExtendedRules())
                };

                var newId = await _repository.CreateAttendancePolicyAsync(model);

                _logger.LogInformation("✅ Created new Attendance Policy with ID={Id} for CompanyId={CompanyId}", newId, companyId);

                return new AttendancePolicyResponse
                {
                    AttendancePolicyId = newId,
                    PolicyName = model.PolicyName,
                    Description = model.Description,
                    IsActive = model.IsActive,
                    EffectiveFrom = model.EffectiveFrom,
                    EffectiveTo = model.EffectiveTo,
                    FullDayHours = model.FullDayHours,
                    HalfDayHours = model.HalfDayHours,

                    AttendanceInputConfig = model.AttendanceInputConfig,
                    EscalationConfig = model.EscalationConfig,
                    SalaryIntegration = model.SalaryIntegration,
                    ExceptionHandling = model.ExceptionHandling,
                    ShiftIds = model.ShiftIds,
                    WorkTypeIds = model.WorkTypeIds,
                    DepartmentIds = model.DepartmentIds,
                    LocationIds = model.LocationIds,
                    LatePolicyIds = model.LatePolicyIds,
                    OTPolicyIds = model.OTPolicyIds,
                    OTRateSlabIds = model.OTRateSlabIds,
                    BonusPolicyIds = model.BonusPolicyIds,
                    SpecialAllowancePolicyIds = model.SpecialAllowancePolicyIds,
                    HolidayListIds = model.HolidayListIds,
                    LeaveTypeIds = model.LeaveTypeIds,
                    ComplianceIds = model.ComplianceIds,
                    ComplianceRuleIds = model.ComplianceRuleIds,

                    ExtendedRules = JsonConvert.DeserializeObject<AttendancePolicyExtendedRules>(
          model.AdditionalMetadataJson ?? "{}"),

                    CreatedOn = model.CreatedOn,
                    CreatedBy = model.CreatedBy,
                    CompanyId = model.CompanyId
                };

            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "❌ Null request in CreateAttendancePolicyAsync: {Message}", ex.Message);
                throw;
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "❌ Validation failed in CreateAttendancePolicyAsync: {Message}", ex.Message);
                throw;
            }
            catch (UserFriendlyException)
            {
                // DO NOT wrap this. Let controller handle it directly.
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Unexpected error while creating attendance policy.");
                throw new InvalidOperationException("An unexpected error occurred while creating attendance policy.", ex);
            }

        }

        #endregion

        #region 📋 Get Attendance Policy Responses
        public async Task<List<AttendancePolicyResponse>> GetAttendancePolicyResponsesAsync()
        {
            int companyId = GetCurrentCompanyId();

            try
            {
                _logger.LogInformation("📄 Fetching all attendance policies for CompanyId={CompanyId}", companyId);

                var policies = await _repository.GetAllAttendancePoliciesAsync(companyId);

                var response = policies.Select(p => new AttendancePolicyResponse
                {
                    AttendancePolicyId = p.AttendancePolicyId,
                    PolicyName = p.PolicyName,
                    Description = p.Description,
                    EffectiveFrom = p.EffectiveFrom,
                    EffectiveTo = p.EffectiveTo,
                    FullDayHours = p.FullDayHours,
                    HalfDayHours = p.HalfDayHours,
                    IsActive = p.IsActive,

                    ShiftIds = p.ShiftIds ?? new List<int>(),
                    WorkTypeIds = p.WorkTypeIds ?? new List<int>(),
                    DepartmentIds = p.DepartmentIds ?? new List<int>(),
                    LocationIds = p.LocationIds ?? new List<int>(),
                    LatePolicyIds = p.LatePolicyIds ?? new List<int>(),
                    OTPolicyIds = p.OTPolicyIds ?? new List<int>(),
                    OTRateSlabIds = p.OTRateSlabIds ?? new List<int>(),
                    BonusPolicyIds = p.BonusPolicyIds ?? new List<int>(),
                    SpecialAllowancePolicyIds = p.SpecialAllowancePolicyIds ?? new List<int>(),
                    HolidayListIds = p.HolidayListIds ?? new List<int>(),
                    LeaveTypeIds = p.LeaveTypeIds ?? new List<int>(),
                    ComplianceIds = p.ComplianceIds ?? new List<int>(),
                    ComplianceRuleIds = p.ComplianceRuleIds ?? new List<int>(),

                    AttendanceInputConfig = p.AttendanceInputConfig ?? new AttendanceInputConfig(),
                    EscalationConfig = p.EscalationConfig ?? new EscalationConfig(),
                    SalaryIntegration = p.SalaryIntegration ?? new SalaryIntegrationConfig(),
                    ExceptionHandling = p.ExceptionHandling ?? new ExceptionHandlingConfig(),

                    AdditionalMetadataJson = p.AdditionalMetadataJson ?? "{}",

                    CreatedBy = p.CreatedBy,
                    CreatedOn = p.CreatedOn,
                    UpdatedBy = p.UpdatedBy,
                    UpdatedOn = p.UpdatedOn,
                    CompanyId = p.CompanyId
                }).ToList();

                _logger.LogInformation("✅ Retrieved {Count} attendance policies for CompanyId={CompanyId}", response.Count, companyId);

                return response;
            }
            catch (UserFriendlyException)
            {
                // 👌 Don't touch this. Let controller handle.
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Unexpected error while retrieving attendance policies for CompanyId={CompanyId}", companyId);

                // 🔥 Pass exact error forward — don’t silently hide it
                throw new InvalidOperationException(
                    "Failed to fetch attendance policies. Internal error occurred.",
                    ex
                );
            }
        }
        #endregion
    }
}
