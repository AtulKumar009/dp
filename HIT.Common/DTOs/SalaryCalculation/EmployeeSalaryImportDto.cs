using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryCalculation
{
    public class EmployeeSalaryImportDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        // Earnings (inputs only)
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal ConveyanceAllowance { get; set; }
        public decimal FixedAllowance { get; set; }
        public decimal Bonus { get; set; }
        public decimal Arrears { get; set; }
        public decimal OvertimeRate { get; set; }
        public decimal LeaveEncashment { get; set; }
        public decimal SpecialAllowance { get; set; }

        // Deductions (inputs only)
        public decimal PFEmployee { get; set; }
        public decimal ESICEmployee { get; set; }
        public decimal ProfessionalTax { get; set; }
        public decimal TDS { get; set; }
        public decimal LoanRepayment { get; set; }
        public decimal OtherDeductions { get; set; }
    }
}
