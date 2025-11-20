using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
    public class SalaryEntity 
    {
        public int SalaryId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; }=string.Empty;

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
        public decimal OvertimeAmount { get; set; } // ✅ NEW
        public decimal LeaveEncashment { get; set; }
        public decimal SpecialAllowance { get; set; }
        public decimal AdjustedOvertimeHours { get; set; }
        public decimal AdjustedOvertimeAmount { get; set; }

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
        public int Status { get; set; }
        public string? StatusName { get; set; }
        public DateTime? PaymentDate { get; set; }

        // ✅ System-Calculated Fields
        public decimal GrossEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public decimal CTC { get; set; }

        // Salary processing info
        public bool IsProcessedToSalary { get; set; } = false;
        public int? SalaryProcessId { get; set; }
        public DateTime? SalaryPeriod { get; set; }

        // 🔧 ADD THESE FOR AUDIT
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int CompanyId { get; set; }
    }

}
