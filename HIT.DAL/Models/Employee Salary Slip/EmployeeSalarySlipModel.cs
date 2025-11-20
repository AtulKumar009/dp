using HIT.DAL.Models.Bank_Details;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.Salary;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Employee_Salary_Slip
{
    public class EmployeeSalarySlipModel
    {

        [Key]
        public int EmployeeSalarySlipId { get; set; } 

        public string PayPeriod {get; set;}
        public DateTime PayDate { get; set; } = DateTime.Now;




        //Relational mAPPING
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<Departments>Department { get; set; } = new List<Departments>();
        public ICollection<WorkLocation> WorkLocations { get; set; } = new List<WorkLocation>();
        public ICollection<BankDetails> BankDetail { get; set; } = new List<BankDetails>();
        public ICollection<SalaryDetails> SalaryDetail { get; set; } = new List<SalaryDetails>();



        //Mapping Tables
        public class Employee
        {
            public int Id { get; set; }
            public string EmployeeCode { get; set; }
            public string FullName { get; set; }
            public DateTime DateOfJoining { get; set; }
            public string WorkEmail { get; set; }

        }

        public class  Departments
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public class WorkLocation
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }
        public class  BankDetails
        {
            public int BankDetailId { get; set; }
            public string BankName { get; set; }

            public string AccountNumber { get; set; }
            public string? AccountHolderName { get; set; }

        }
        public class SalaryDetails
        {
            public int SalaryId { get; set; }
            public int EmployeeId { get; set; }
            public decimal HRA { get; set; }
            public decimal BasicSalary { get; set; }
            public decimal FixedAllowance { get; set; }
            public decimal Bonus { get; set; }
            public decimal Arrears { get; set; }
            public decimal OvertimeHours { get; set; }
            public decimal OvertimeRate { get; set; }
            public decimal OvertimeAmount { get; set; }
            public decimal LeaveEncashment { get; set; }
            public decimal SpecialAllowance { get; set; }
            public decimal Earnings { get; set; }
            public decimal ConveyanceAllowance { get; set; }

            public decimal OtherAllowances { get; set; }
            public decimal Deductions { get; set; }
            public decimal NetPay { get; set; }
            public int TotalWorkingDays { get; set; }
            public DateTime? PaymentDate { get; set; }
        }
    }
}
