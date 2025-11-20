using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.Enums.PF;


namespace HIT.Common.DTOs.PF
{
    public class createPFEmployeeMappingRequest
    {
        public int EmployeeId { get; set; }
        public string? PfNumber { get; set; }
        public bool IsOptedOut { get; set; }
        public int PFSettingsId { get; set; }

        // Overrides
        public OverrideCalculationType? OverrideCalculationType { get; set; }
        public decimal? OverridePercentage { get; set; }
        public decimal? OverrideFixedAmount { get; set; }

        // Versioning
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        // public int CompanyId { get; set; }

      //  public List<string> AppliesOnComponents { get; set; } = new List<string>();


    }
}
