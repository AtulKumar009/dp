using HIT.DAL.Models.Base;
using System;

namespace HIT.DAL.Models.Salary
{
    public class SalaryDetails : AuditInfo
    {
        public int SalaryId { get; set; }
        public int EmployeeId { get; set; } // ✅ Fixed typo: "EmployedId" ➜ "EmployeeId"
        public int Month { get; set; }
        public int Year { get; set; }
        public int EmployeeCategory { get; set; }

        // Earnings
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal ConveyanceAllowance { get; set; }
        public decimal FixedAllowance { get; set; }
        public decimal Bonus { get; set; }
        public decimal Arrears { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimeRate { get; set; }
        public decimal OvertimeAmount { get; set; } // Calculated as Hours * Rate
        public decimal LeaveEncashment { get; set; }
        public decimal SpecialAllowance { get; set; }

        // Deductions
        public decimal PFEmployee { get; set; }
        public decimal ESICEmployee { get; set; }
        public decimal ProfessionalTax { get; set; }
        public decimal TDS { get; set; }
        public decimal LoanRepayment { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal AdjustedOvertimeHours { get; set; }
        public decimal AdjustedOvertimeAmount { get; set; }

        // Calculated
        public decimal GrossEarnings { get; set; }      // Earnings before deductions
        public decimal TotalDeductions { get; set; }    // All deductions combined
        public decimal NetSalary { get; set; }          // Gross - Deductions
        public decimal CTC { get; set; }                // Company cost to company

        // Meta
        public int AbsentDays { get; set; }
        public int TotalWorkingDays { get; set; }
        public int Status { get; set; } // Pending = 1, Approved = 2, Paid = 3
        public DateTime? PaymentDate { get; set; }
        public int CompanyId { get; set; }
    }
}
