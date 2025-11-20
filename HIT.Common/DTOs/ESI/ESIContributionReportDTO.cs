using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ESI
{
    public class ESIContributionReportDTO
    {
        // Transaction fields
        public int ContributionId { get; set; }
        public int CompanyId { get; set; }
        public int EmployeeId { get; set; }
        public int RuleId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal PayDays { get; set; }
        public decimal ESIWages { get; set; }
        public decimal EmployeeContribution { get; set; }
        public decimal EmployerContribution { get; set; }
        public decimal TotalContribution { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        // Employee details
        public string EmployeeName { get; set; } = "NA";
        public string Department { get; set; } = "NA";
        public string PayCode { get; set; } = "NA";
        public string ESINumber { get; set; } = "NA";

    }
}
