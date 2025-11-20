using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.AdvancePay
{
    public interface ISalaryAdvanceIntegrationService
    {
        Task<decimal> CalculateLoanDeductionAsync(int employeeId, int companyId, int month, int year);
        Task ProcessAdvanceDeductionsAndUpdateSalaryAsync(int employeeId, int companyId, int month, int year);
    }

    public class LoanDeductionDetails
    {
        public decimal TotalDeduction { get; set; }
        public List<AdvanceDeductionItem> Deductions { get; set; }
    }

    public class AdvanceDeductionItem
    {
        public int AdvancePaymentId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }
}
