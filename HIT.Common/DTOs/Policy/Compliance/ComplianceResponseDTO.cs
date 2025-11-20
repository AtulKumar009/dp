using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Compliance
{
    public class ComplianceResponseDTO
    {
        public int ComplianceId { get; set; }
        public string ComplianceName { get; set; }
        public string ComplianceCode { get; set; }
        public bool IsEnabled { get; set; }
        public string Description { get; set; }
        public string? ApplicableStates { get; set; }
        public int RuleCount { get; set; }
        public string? Status { get; set; }
        public bool IsDeleted { get; set; }

    }
}
