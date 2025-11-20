using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Salary
{
    public class SalaryExcelDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public int EmployeeCategory { get; set; } 
        public int Month { get; set; }
        public int Year { get; set; }

        // Earnings
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal ConveyanceAllowance { get; set; }
        public decimal FixedAllowance { get; set; }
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

        public int AbsentDays { get; set; }
        public int TotalWorkingDays { get; set; }
      
        public DateTime PaymentDate { get; set; }

        public decimal GrossEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public decimal CTC { get; set; }
    }
}
