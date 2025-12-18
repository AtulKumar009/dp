using System;

namespace HIT.DAL.Models.Policy.Compliance
{
    using System;

    namespace HIT.DAL.Models.Policy.Compliance
    {
        public class ComplianceRuleDetail
        {
            public int ComplianceRuleDetailId { get; set; } // PK
            public int ComplianceId { get; set; }           // FK to ComplianceMaster

            // Multi-tenant
            public int CompanyId { get; set; }              // NEW: for per-company uniqueness

            // 🏷️ Identification
            public string? RuleName { get; set; }
            public string? RuleCode { get; set; }
            public string? RuleType { get; set; }           // e.g., OT_LIMIT, SHIFT_HOURS
            public string? Description { get; set; }

            // 🔧 Core Logic - Rule Engine Style
            public string? Operator { get; set; }           // >, <, ==, BETWEEN
            public string? Value { get; set; }
            public string? Message { get; set; }
            public bool? IsEnabled { get; set; }

            // 📈 Domain-Specific Logic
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

            // ⏳ Advanced Optional
            public DateTime? EffectiveFrom { get; set; }
            public DateTime? EffectiveTo { get; set; }
            public int? GracePeriodInMinutes { get; set; }
            public int? ToleranceLimit { get; set; }

            // 🔄 Rule Grouping & Linking
            public int? ParentRuleId { get; set; }
            public string? RuleGroupCode { get; set; }

            // ⚡ Triggering & Actions
            public string? ActionType { get; set; }
            public bool? AutoTriggerWorkflow { get; set; }
            public bool? RequiresAudit { get; set; }
            public string? ExceptionHandlingMode { get; set; }
            public int? NotificationTemplateId { get; set; }
            public string? PenaltyType { get; set; }
            public string? AdditionalMetadataJson { get; set; }

            // 🆕 Advanced Fields
            public int? ExecutionOrder { get; set; }
            public string? ValidationType { get; set; }
            public string? AppliesToEntity { get; set; }
            public bool? IsUserEditable { get; set; }
            public string? ScopeLevel { get; set; }
            public string? Tags { get; set; }
            public int? PolicyId { get; set; }

            // 🕵️ Audit Trail
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? UpdatedBy { get; set; }
            public DateTime? UpdatedDate { get; set; }

            public bool? IsDeleted { get; set; }
            public string? Status { get; set; }
        }
    }

}
