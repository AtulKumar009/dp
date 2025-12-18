using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.SalaryStruct;
using HIT.Common.DTOs.SalaryStruct;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.SalaryStruct;
using HIT.DAL.Models.SalaryStruct;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.SalaryStruct
{
    public class AttendanceSalaryRuleService : IAttendanceSalaryRuleService
    {
        private readonly IAttendanceSalaryRuleRepository _ruleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<AttendanceSalaryRuleService> _logger;
        private readonly IEmployeeService _employeeService;

        public AttendanceSalaryRuleService(
            IAttendanceSalaryRuleRepository ruleRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<AttendanceSalaryRuleService> logger,
            IEmployeeService employeeService)
        {
            _ruleRepository = ruleRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
            _employeeService = employeeService;
        }

        // =====================================================
        // Helpers
        // =====================================================
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User authentication failed.");

            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company ID missing from request.");

            return companyId.Value;
        }

        // =====================================================
        // CREATE
        // =====================================================
        public async Task<AttendanceSalaryRuleResponse> CreateAttendanceSalaryRuleAsync(
      AttendanceSalaryRuleRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // 🔒 Check if rule already exists for company
                var existingRule = await _ruleRepository.GetAllAsync(companyId);

                if (existingRule != null && existingRule.Any())
                {
                    throw new ArgumentException(
                        "Attendance salary rule already exists for this company. Please update the existing rule.");
                }

                var entity = new AttendanceSalaryRule
                {
                    CompanyId = companyId,

                    // Map request to entity
                    ProrateEarningsByPresentDays = request.ProrateEarningsByPresentDays,
                    ProrateDeductionsByPresentDays = request.ProrateDeductionsByPresentDays,
                    MinDaysForFullSalary = request.MinDaysForFullSalary,
                    RoundingPolicyForPresentDays = request.RoundingPolicyForPresentDays,

                    IncludeWeekOffAsPresent = request.IncludeWeekOffAsPresent,
                    IncludeHolidaysAsPresent = request.IncludeHolidaysAsPresent,
                    IncludeHalfDayAsHalf = request.IncludeHalfDayAsHalf,

                    FullDayHours = request.FullDayHours,
                    HalfDayHours = request.HalfDayHours,
                    MinimumPresentHoursForFullDay =request.MinimumPresentHoursForFullDay,
                    MinimumPresentHoursForHalfDay = request.MinimumPresentHoursForHalfDay,

                    AutoConvertAbsentToLeave = request.AutoConvertAbsentToLeave,
                    AutoConvertLateToLeave = request.AutoConvertLateToLeave,
                    AutoConvertShortHoursToLeave = request.AutoConvertShortHoursToLeave,
                    LeaveConversionPriority = request.LeaveConversionPriority,

                    ApplyShortHoursDeduction = request.ApplyShortHoursDeduction,
                    AllowedShortHoursPerMonth = request.AllowedShortHoursPerMonth,
                    ShortHoursDeductionType = request.ShortHoursDeductionType,

                    CountOTAsPresent = request.CountOTAsPresent,
                    ReducePresentDaysIfNoMinHours = request.ReducePresentDaysIfNoMinHours,

                    GraceMinutesPerDay = request.GraceMinutesPerDay,
                    GraceMinutesPerMonth = request.GraceMinutesPerMonth,
                    MaxGraceCount = request.MaxGraceCount,

                    AllowHalfDayLOP = request.AllowHalfDayLOP,
                    AllowQuarterDayLOP = request.AllowQuarterDayLOP,
                    AutoLOPIfMinHoursNotMet = request.AutoLOPIfMinHoursNotMet,

                    MakeCTCEqualNetSalary = request.MakeCTCEqualNetSalary,
                    AllowNegativeSalary = request.AllowNegativeSalary,
                    NetSalaryRoundingPolicy = request.NetSalaryRoundingPolicy,
                    RoundingNearestValue = request.RoundingNearestValue,

                    ApplyMinimumWageCheck = request.ApplyMinimumWageCheck,
                    ApplyPFESIEligibilityRules = request.ApplyPFESIEligibilityRules,

                    TreatWorkFromHomeAsPresent = request.TreatWorkFromHomeAsPresent,
                    TreatOnDutyAsPresent = request.TreatOnDutyAsPresent,
                    ApplyHolidayMultiplierOnOvertime = request.ApplyHolidayMultiplierOnOvertime,
                    AutoApproveAttendanceIfGeoFenceFails = request.AutoApproveAttendanceIfGeoFenceFails,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                var id = await _ruleRepository.CreateAsync(entity);

                if (id <= 0)
                    throw new Exception("Failed to create attendance salary rule.");

                entity.Id = id;

                return MapToResponse(entity);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error while creating AttendanceSalaryRule");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating AttendanceSalaryRule");
                throw new Exception(
                    "Attendance salary rule already exists or could not be saved.");
            }
        }

        // =====================================================
        // UPDATE
        // =====================================================
        public async Task<bool> UpdateAttendanceSalaryRuleAsync(AttendanceSalaryRuleRequest request, int Id)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // Get rule
                var existing = await _ruleRepository.GetByIdAsync(Id, companyId);
                if (existing == null)
                    throw new Exception("Attendance salary rule not found.");

                // Map updated fields
                existing.ProrateEarningsByPresentDays = request.ProrateEarningsByPresentDays;
                existing.ProrateDeductionsByPresentDays = request.ProrateDeductionsByPresentDays;
                existing.MinDaysForFullSalary = request.MinDaysForFullSalary;
                existing.RoundingPolicyForPresentDays = request.RoundingPolicyForPresentDays;

                existing.IncludeWeekOffAsPresent = request.IncludeWeekOffAsPresent;
                existing.IncludeHolidaysAsPresent = request.IncludeHolidaysAsPresent;
                existing.IncludeHalfDayAsHalf = request.IncludeHalfDayAsHalf;

                existing.FullDayHours = request.FullDayHours;
                existing.HalfDayHours = request.HalfDayHours;
                existing.MinimumPresentHoursForFullDay = request.MinimumPresentHoursForFullDay;
                existing.MinimumPresentHoursForHalfDay = request.MinimumPresentHoursForHalfDay;

                existing.AutoConvertAbsentToLeave = request.AutoConvertAbsentToLeave;
                existing.AutoConvertLateToLeave = request.AutoConvertLateToLeave;
                existing.AutoConvertShortHoursToLeave = request.AutoConvertShortHoursToLeave;
                existing.LeaveConversionPriority = request.LeaveConversionPriority;

                existing.ApplyShortHoursDeduction = request.ApplyShortHoursDeduction;
                existing.AllowedShortHoursPerMonth = request.AllowedShortHoursPerMonth;
                existing.ShortHoursDeductionType = request.ShortHoursDeductionType;

                existing.CountOTAsPresent = request.CountOTAsPresent;
                existing.ReducePresentDaysIfNoMinHours = request.ReducePresentDaysIfNoMinHours;

                existing.GraceMinutesPerDay = request.GraceMinutesPerDay;
                existing.GraceMinutesPerMonth = request.GraceMinutesPerMonth;
                existing.MaxGraceCount = request.MaxGraceCount;

                existing.AllowHalfDayLOP = request.AllowHalfDayLOP;
                existing.AllowQuarterDayLOP = request.AllowQuarterDayLOP;
                existing.AutoLOPIfMinHoursNotMet = request.AutoLOPIfMinHoursNotMet;

                existing.MakeCTCEqualNetSalary = request.MakeCTCEqualNetSalary;
                existing.AllowNegativeSalary = request.AllowNegativeSalary;
                existing.NetSalaryRoundingPolicy = request.NetSalaryRoundingPolicy;
                existing.RoundingNearestValue = request.RoundingNearestValue;

                existing.ApplyMinimumWageCheck = request.ApplyMinimumWageCheck;
                existing.ApplyPFESIEligibilityRules = request.ApplyPFESIEligibilityRules;

                existing.TreatWorkFromHomeAsPresent = request.TreatWorkFromHomeAsPresent;
                existing.TreatOnDutyAsPresent = request.TreatOnDutyAsPresent;
                existing.ApplyHolidayMultiplierOnOvertime = request.ApplyHolidayMultiplierOnOvertime;
                existing.AutoApproveAttendanceIfGeoFenceFails = request.AutoApproveAttendanceIfGeoFenceFails;

                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = userId;

                return await _ruleRepository.UpdateAsync(existing);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating AttendanceSalaryRule");
                throw new Exception("Could not update the attendance salary rule.");
            }
        }

        // =====================================================
        // GET BY ID
        // =====================================================
        public async Task<AttendanceSalaryRuleResponse?> GetAttendanceSalaryRuleByIdAsync(int id)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var entity = await _ruleRepository.GetByIdAsync(id, companyId);
                if (entity == null)
                    return null;

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching AttendanceSalaryRule by ID {ID}", id);
                throw new Exception("Unable to fetch attendance salary rule.");
            }
        }

        // =====================================================
        // GET ALL (COMPANY)
        // =====================================================
        public async Task<List<AttendanceSalaryRuleResponse>> GetAllAttendanceSalaryRuleAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var
list = await _ruleRepository.GetAllAsync(companyId);

                return list.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all AttendanceSalaryRules");
                throw new Exception("Unable to load attendance salary rules.");
            }
        }

        // =====================================================
        // Mapper
        // =====================================================
        private AttendanceSalaryRuleResponse MapToResponse(AttendanceSalaryRule entity)
        {
            return new AttendanceSalaryRuleResponse
            {
                Id = entity.Id,
                CompanyId = entity.CompanyId,

                ProrateEarningsByPresentDays = entity.ProrateEarningsByPresentDays,
                ProrateDeductionsByPresentDays = entity.ProrateDeductionsByPresentDays,
                MinDaysForFullSalary = entity.MinDaysForFullSalary,
                RoundingPolicyForPresentDays = entity.RoundingPolicyForPresentDays,

                IncludeWeekOffAsPresent = entity.IncludeWeekOffAsPresent,
                IncludeHolidaysAsPresent = entity.IncludeHolidaysAsPresent,
                IncludeHalfDayAsHalf = entity.IncludeHalfDayAsHalf,

                FullDayHours = entity.FullDayHours,
                HalfDayHours = entity.HalfDayHours,
                MinimumPresentHoursForFullDay = entity.MinimumPresentHoursForFullDay,
                MinimumPresentHoursForHalfDay = entity.MinimumPresentHoursForHalfDay,

                AutoConvertAbsentToLeave = entity.AutoConvertAbsentToLeave,
                AutoConvertLateToLeave = entity.AutoConvertLateToLeave,
                AutoConvertShortHoursToLeave = entity.AutoConvertShortHoursToLeave,
                LeaveConversionPriority = entity.LeaveConversionPriority,

                ApplyShortHoursDeduction = entity.ApplyShortHoursDeduction,
                AllowedShortHoursPerMonth = entity.AllowedShortHoursPerMonth,
                ShortHoursDeductionType = entity.ShortHoursDeductionType,

                CountOTAsPresent = entity.CountOTAsPresent,
                ReducePresentDaysIfNoMinHours = entity.ReducePresentDaysIfNoMinHours,

                GraceMinutesPerDay = entity.GraceMinutesPerDay,
                GraceMinutesPerMonth = entity.GraceMinutesPerMonth,
                MaxGraceCount = entity.MaxGraceCount,

                AllowHalfDayLOP = entity.AllowHalfDayLOP,
                AllowQuarterDayLOP = entity.AllowQuarterDayLOP,
                AutoLOPIfMinHoursNotMet = entity.AutoLOPIfMinHoursNotMet,

                MakeCTCEqualNetSalary = entity.MakeCTCEqualNetSalary,
                AllowNegativeSalary = entity.AllowNegativeSalary,
                NetSalaryRoundingPolicy = entity.NetSalaryRoundingPolicy,
                RoundingNearestValue = entity.RoundingNearestValue,

                ApplyMinimumWageCheck = entity.ApplyMinimumWageCheck,
                ApplyPFESIEligibilityRules = entity.ApplyPFESIEligibilityRules,

                TreatWorkFromHomeAsPresent = entity.TreatWorkFromHomeAsPresent,
                TreatOnDutyAsPresent = entity.TreatOnDutyAsPresent,
                ApplyHolidayMultiplierOnOvertime = entity.ApplyHolidayMultiplierOnOvertime,
                AutoApproveAttendanceIfGeoFenceFails = entity.AutoApproveAttendanceIfGeoFenceFails,

                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }
    }
}