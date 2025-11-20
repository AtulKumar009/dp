using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryCalculation
{
    public class EmployeeSalaryUpdateRequest
    {
        /// <summary>
        /// Unique identifier of the salary record to update.
        /// </summary>
        public int EmployeeSalaryEntityID { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeCode { get; set; }

        public string EmployeeName { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal HRA { get; set; }

        public decimal ConveyanceAllowance { get; set; }

        public decimal FixedAllowance { get; set; }

        public decimal Bonus { get; set; }

        public decimal Arrears { get; set; }

        public decimal OvertimeRate { get; set; }

        public decimal LeaveEncashment { get; set; }

        public decimal SpecialAllowance { get; set; }

        public decimal PFEmployee { get; set; }

        public decimal ESICEmployee { get; set; }

        public decimal ProfessionalTax { get; set; }

        public decimal TDS { get; set; }

        public decimal LoanRepayment { get; set; }

        public decimal OtherDeductions { get; set; }
    }
}
