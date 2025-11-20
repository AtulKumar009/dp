using HIT.Common.Enums.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class CreatePFSettingsResponse
    {
        public int PFSettingsId { get; set; }
        public int CompanyId { get; set; }
        public bool IsPfEnabled { get; set; }

        public CalculationType CalculationType { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? FixedAmount { get; set; }

        public AppliesOn AppliesOn { get; set; }
        public string? CustomFormula { get; set; }

        public decimal EmployeeShare { get; set; }
        public decimal EmployerShare { get; set; }

        public decimal? WageLimit { get; set; }
        public bool IsRestrictedToWageLimit { get; set; }
        public int? MinServiceMonths { get; set; }
        public RoundingMethod RoundingMethod { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
        public List<string> AppliesOnComponents { get; set; } = new List<string>();

        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

}