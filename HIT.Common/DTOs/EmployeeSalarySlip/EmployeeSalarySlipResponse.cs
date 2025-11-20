namespace HIT.Common.DTOs.EmployeeSalarySlip
{
    public class EmployeeSalarySlipResponse
    {
        public int EmployeeSalarySlipId { get; set; }
        public string PayPeriod { get; set; }
        public DateTime PayDate { get; set; }

        // Employee Info
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string WorkEmail { get; set; }

        // Department
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        // Work Location
        public int WorkLocationId { get; set; }
        public string WorkLocationName { get; set; }

        // Bank Info
        public int BankDetailId { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string AccountHolderName { get; set; }

        // Salary Info
        public int SalaryId { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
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
