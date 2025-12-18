using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Compliance
{
    public class ComplianceRuleDetailResponseDto
    {
        public int ComplianceRuleDetailId { get; set; }
        public int ComplianceId { get; set; }

        public string? RuleName { get; set; }
        public string? RuleCode { get; set; }
        public string? RuleType { get; set; }
        public string? Description { get; set; }

        public string? Operator { get; set; }
        public string? Value { get; set; }
        public string? Message { get; set; }
        public bool? IsEnabled { get; set; }

        public decimal? MaxHoursPerDay { get; set; }
        public decimal? MaxHoursPerWeek { get; set; }
        public decimal? MaxHoursPerMonth { get; set; }

        public decimal? ShiftHourCap { get; set; }
        public decimal? BreakHourCap { get; set; }
        public decimal? WeeklyOffCap { get; set; }
        public decimal? MaxOvertimeHours { get; set; }

        public bool? AllowMultipleShifts { get; set; }
        public bool? IsOTAllowedOnHoliday { get; set; }
        public decimal? OTMultiplier { get; set; }
        public string? RuleApplicableFor { get; set; }
        public string? ApplicableStates { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public int? GracePeriodInMinutes { get; set; }
        public int? ToleranceLimit { get; set; }
        public int CompanyId { get; set; }

        public int? ParentRuleId { get; set; }
        public string? RuleGroupCode { get; set; }

        public string? ActionType { get; set; }
        public bool? AutoTriggerWorkflow { get; set; }
        public bool? RequiresAudit { get; set; }
        public string? ExceptionHandlingMode { get; set; }
        public int? NotificationTemplateId { get; set; }
        public string? PenaltyType { get; set; }
        public string? AdditionalMetadataJson { get; set; }

        public int? ExecutionOrder { get; set; }
        public string? ValidationType { get; set; }
        public string? AppliesToEntity { get; set; }
        public bool? IsUserEditable { get; set; }
        public string? ScopeLevel { get; set; }
        public string? Tags { get; set; }
        public int? PolicyId { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool? IsDeleted { get; set; }
        public string? Status { get; set; }
    }
}
