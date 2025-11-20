using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.SalaryCalculation
{
    public class CalculatedSalary
    {
        public int CalculatedSalaryId { get; set; } // PK, identity

        // Employee Info
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        // Salary Period
        public int Month { get; set; }
        public int Year { get; set; }

        // Attendance info
        public int AbsentDays { get; set; }
        public int TotalWorkingDays { get; set; }

        // Earnings
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal ConveyanceAllowance { get; set; }
        public decimal FixedAllowance { get; set; }
        public decimal Bonus { get; set; }
        public decimal Arrears { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimeRate { get; set; }
        public decimal OvertimeAmount { get; set; }
        public decimal LeaveEncashment { get; set; }
        public decimal SpecialAllowance { get; set; }

        // Deductions
        public decimal PFEmployee { get; set; }
        public decimal ESICEmployee { get; set; }
        public decimal ProfessionalTax { get; set; }
        public decimal TDS { get; set; }
        public decimal LoanRepayment { get; set; }
        public decimal OtherDeductions { get; set; }

        // Calculated totals
        public decimal GrossEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public decimal CTC { get; set; }
        public int CompanyId { get; set; }

        // Audit info
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        // ✅ Use StatusMaster instead of magic number
        public int StatusId { get; set; } // FK to StatusMaster
    }
}