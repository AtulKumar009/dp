using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Salary
{
    public class SalaryDetailsRequestDto
    {
        public int EmployeeId { get; set; }
        public int OrgId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int EmployeeCategory { get; set; } // 1: Worker, 2: Staff

        // Earnings
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal ConveyanceAllowance { get; set; }
        public decimal FixedAllowance { get; set; }
        public int CompanyId { get; set; }

        public decimal Bonus { get; set; }
        public decimal Arrears { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimeRate { get; set; }
        public decimal LeaveEncashment { get; set; }
        public decimal SpecialAllowance { get; set; }

        // Deductions
        public decimal PFEmployee { get; set; }
        public decimal ESICEmployee { get; set; }
        public decimal ProfessionalTax { get; set; }
        public decimal TDS { get; set; }
        public decimal LoanRepayment { get; set; }
        public decimal OtherDeductions { get; set; }

        // Meta
        public int AbsentDays { get; set; }
        public int TotalWorkingDays { get; set; }
        public int Status { get; set; } // Pending = 1, Approved = 2, Paid = 3
        public DateTime? PaymentDate { get; set; }
    }

}
