using System;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class ComplianceRuleDetail
    {
        public int ComplianceRuleDetailId { get; set; }         // PK
        public int ComplianceId { get; set; }                   // FK to ComplianceMaster

        // 🏷️ Identification
        public string? RuleName { get; set; }
        public string? RuleCode { get; set; }
        public string? RuleType { get; set; }                   // e.g., OT_LIMIT, SHIFT_HOURS
        public string? Description { get; set; }

        // 🔧 Core Logic - Rule Engine Style
        public string? Operator { get; set; }                   // >, <, ==, BETWEEN
        public string? Value { get; set; }                      // "5", "2024-12-31"
        public string? Message { get; set; }                    // Show when violated
        public bool? IsEnabled { get; set; }

        // 📈 Domain-Specific Logic (Attendance/Work Hours)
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
        public string? RuleApplicableFor { get; set; }           // FT/PT/Contractual
        public string? ApplicableStates { get; set; }            // comma-separated

        // ⏳ Advanced Optional
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public int? GracePeriodInMinutes { get; set; }
        public int? ToleranceLimit { get; set; }

        // 🔄 Rule Grouping & Linking
        public int? ParentRuleId { get; set; }                   // FK to self
        public string? RuleGroupCode { get; set; }

        // ⚡ Triggering & Actions
        public string? ActionType { get; set; }                  // NOTIFY, ESCALATE, DEDUCT
        public bool? AutoTriggerWorkflow { get; set; }
        public bool? RequiresAudit { get; set; }
        public string? ExceptionHandlingMode { get; set; }       // SKIP, ALERT, etc.
        public int? NotificationTemplateId { get; set; }         // FK
        public string? PenaltyType { get; set; }                 // FIXED / PERCENTAGE
        public string? AdditionalMetadataJson { get; set; }      // Raw future config

        // 🆕🔼 New Advanced Fields
        public int? ExecutionOrder { get; set; }                 // Rule execution priority
        public string? ValidationType { get; set; }              // HARD / SOFT / INFO
        public string? AppliesToEntity { get; set; }             // EMPLOYEE / SHIFT / LOCATION
        public bool? IsUserEditable { get; set; }                // Rule lock flag
        public string? ScopeLevel { get; set; }                  // GLOBAL / DEPARTMENT / TEAM
        public string? Tags { get; set; }                        // "OT,Daily,Shift"
        public int? PolicyId { get; set; }                       // FK to a higher-level policy

        // 🕵️ Audit Trail
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool? IsDeleted { get; set; }
        public string? Status { get; set; }
    }
}
