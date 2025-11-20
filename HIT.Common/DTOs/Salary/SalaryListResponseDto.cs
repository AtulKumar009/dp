public class SalaryListResponseDto
{
    public int SalaryId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }  // optional: join with Employee repo
    public int Month { get; set; }
    public int Year { get; set; }
    public int EmployeeCategory { get; set; }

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

    public decimal PFEmployee { get; set; }
    public decimal ESICEmployee { get; set; }
    public decimal ProfessionalTax { get; set; }
    public decimal TDS { get; set; }
    public decimal LoanRepayment { get; set; }
    public decimal OtherDeductions { get; set; }

    public decimal GrossEarnings { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public decimal CTC { get; set; }

    public int AbsentDays { get; set; }
    public int TotalWorkingDays { get; set; }
    public int Status { get; set; }

    // ✅ Add this property to include the friendly name
    public string? StatusName { get; set; }

    public DateTime? PaymentDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
