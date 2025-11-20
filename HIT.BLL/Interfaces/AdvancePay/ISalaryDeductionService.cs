using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.AdvancePay
{
    public interface ISalaryDeductionService
    {
        Task<List<DeductionResult>> ProcessMonthlyDeductionsAsync(int companyId, int payrollMonth, int payrollYear);
        Task<List<PendingDeduction>> GetPendingDeductionsByEmployeeAsync(int employeeId, int companyId);
        Task<DeductionResult> ProcessSingleEmployeeDeductionAsync(int employeeId, int companyId, DateTime payrollDate);
    }

    public class DeductionResult
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int TotalAdvances { get; set; }
        public int InstallmentsProcessed { get; set; }
        public decimal TotalDeducted { get; set; }
        public List<InstallmentDeduction> Deductions { get; set; }
    }

    public class InstallmentDeduction
    {
        public int AdvancePaymentId { get; set; }
        public int InstallmentId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class PendingDeduction
    {
        public int AdvancePaymentId { get; set; }
        public string AdvanceType { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAdvanceAmount { get; set; }
        public decimal RemainingBalance { get; set; }
    }
}
