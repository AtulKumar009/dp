using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.PF
{  /// <summary>
   /// Represents one EPF contribution rule stored in DB.
   /// Pure persistence model (no enums here).
   /// </summary>
    public class ContributionRule
    {
        public int ContributionRuleId { get; set; }     // PK
        public string ComponentName { get; set; }       // "Employee PF", "Employer EPS", etc.
        public string Code { get; set; }                // "A/C 1", "A/C 20", etc.
        public string AccountType { get; set; }         // "Fund", "Pension", "Insurance", "Admin"

        // Contribution logic
        public decimal Percentage { get; set; }         // e.g., 12, 8.33, 0.5
        public bool IsEmployerShare { get; set; }       // true = Employer, false = Employee
        public string CalculationType { get; set; }     // "Percentage", "Fixed", "Balance"
        public int? DependsOnRuleId { get; set; }       // for balance / linked rules

        // Ceiling & limits
        public bool HasCeiling { get; set; }
        public decimal? CeilingAmount { get; set; }     // e.g., 15000
        public decimal? MaxContribution { get; set; }   // e.g., 1250 (EPS max)

        // Scope
        public int? CompanyId { get; set; }             // for establishment-specific rules

        // Validity
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        // Meta
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
