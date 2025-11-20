using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Salary
{
    public class OTToSalaryDto
    {
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimeAmount { get; set; }
        public decimal SpecialAllowance { get; set; }

        // Link to salary
        public int? SalaryId { get; set; }    // ✅ added

        // Audit
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
