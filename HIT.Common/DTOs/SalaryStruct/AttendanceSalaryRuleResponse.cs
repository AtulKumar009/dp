using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryStruct
{
    public class AttendanceSalaryRuleResponse
    {
        public int? Id { get; set; }
        public int? CompanyId { get; set; }

        // -------------------------
        // 1. SALARY PRORATION
        // -------------------------
        public bool? ProrateEarningsByPresentDays { get; set; }
        public bool? ProrateDeductionsByPresentDays { get; set; }
        public int? MinDaysForFullSalary { get; set; }
        public string? RoundingPolicyForPresentDays { get; set; } // None/Up/Down/Nearest

        // -------------------------
        // 2. ATTENDANCE COUNTING RULES
        // -------------------------
        public bool? IncludeWeekOffAsPresent { get; set; }
        public bool? IncludeHolidaysAsPresent { get; set; }
        public bool? IncludeHalfDayAsHalf { get; set; }

        // Full/Half day hours
        public decimal? FullDayHours { get; set; }     // ex: 8
        public decimal? HalfDayHours { get; set; }      // ex: 4
        public decimal? MinimumPresentHoursForFullDay { get; set; }
        public decimal? MinimumPresentHoursForHalfDay { get; set; }

        // -------------------------
        // 3. LEAVE CONVERSION RULES
        // -------------------------
        public bool? AutoConvertAbsentToLeave { get; set; }
        public bool? AutoConvertLateToLeave { get; set; }
        public bool? AutoConvertShortHoursToLeave { get; set; }
        public string? LeaveConversionPriority { get; set; } // CL>EL>SL

        // -------------------------
        // 4. SHORT HOURS LOGIC
        // -------------------------
        public bool? ApplyShortHoursDeduction { get; set; }
        public decimal? AllowedShortHoursPerMonth { get; set; }
        public string? ShortHoursDeductionType { get; set; } // HalfDay/FullDay/Amount

        // -------------------------
        // 5. OVERTIME INTEGRATION
        // -------------------------
        public bool? CountOTAsPresent { get; set; }
        public bool? ReducePresentDaysIfNoMinHours { get; set; }

        // -------------------------
        // 6. GRACE RULES
        // -------------------------
        public int? GraceMinutesPerDay { get; set; }
        public int? GraceMinutesPerMonth { get; set; }
        public int? MaxGraceCount { get; set; }

        // -------------------------
        // 7. LOP (Loss of Pay) RULES
        // -------------------------
        public bool? AllowHalfDayLOP { get; set; }
        public bool? AllowQuarterDayLOP { get; set; }
        public bool? AutoLOPIfMinHoursNotMet { get; set; }

        // -------------------------
        // 8. SALARY OUTCOME MANIPULATION
        // -------------------------
        public bool? MakeCTCEqualNetSalary { get; set; }
        public bool? AllowNegativeSalary { get; set; }
        public string? NetSalaryRoundingPolicy { get; set; }   // None/Up/Down/Nearest
        public int? RoundingNearestValue { get; set; }          // 1,5,10,50,100

        // -------------------------
        // 9. COMPLIANCE RULES
        // -------------------------
        public bool? ApplyMinimumWageCheck { get; set; }
        public bool? ApplyPFESIEligibilityRules { get; set; }

        // -------------------------
        // 10. SPECIAL CASE HANDLING
        // -------------------------
        public bool? TreatWorkFromHomeAsPresent { get; set; }
        public bool? TreatOnDutyAsPresent { get; set; }
        public bool? ApplyHolidayMultiplierOnOvertime { get; set; }
        public bool? AutoApproveAttendanceIfGeoFenceFails { get; set; }

        // -------------------------
        // 11. AUDIT
        // -------------------------
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
