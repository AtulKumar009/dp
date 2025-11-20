using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ESI
{
    public class GetESIContributionTransactionResponse
    {
        public string EmployeeName;
        public string ESINumber;

        public int ContributionId { get; set; }
        public int CompanyId { get; set; } // FK -> CompanyMaster
        public int EmployeeId { get; set; } // FK -> EmployeeMaster
        public int RuleId { get; set; } // FK -> ESIRuleMaster

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal PayDays { get; set; }
        public decimal ESIWages { get; set; }
        public decimal EmployeeContribution { get; set; }
        public decimal EmployerContribution { get; set; }
        public decimal TotalContribution { get; set; }

        // Audit fields
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
