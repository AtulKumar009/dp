using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ESI
{
    public class ESIContributionTransactionResponse
    {
        public int ContributionId { get; set; }
        public int CompanyId { get; set; }
        public int EmployeeId { get; set; }
        public int RuleId { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        // Payroll info
        public string PayCode { get; set; } = string.Empty;         // Employee Paycode
        public string EmployeeName { get; set; } = string.Empty;    // Employee full name
        public string Department { get; set; } = string.Empty;      // Department name
       // public string Contractor { get; set; } = "NA";             // Contractor if any
        public string ESINumber { get; set; } = string.Empty;      // Employee ESI No

        public decimal PayDays { get; set; }
        public decimal ESIWages { get; set; }
        public decimal EmployeeContribution { get; set; }
        public decimal EmployerContribution { get; set; }
        public decimal TotalContribution { get; set; }

        // Audit fields
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
