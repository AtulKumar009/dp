using HIT.DAL.Models.AdvancePay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.AdvancePay
{
    public interface IAdvancePaymentRepository
    {
        // ----- AdvancePayment CRUD -----
        Task<int> CreateAsync(AdvancePayment advancePayment);                  // returns AdvancePaymentId
        Task<AdvancePayment?> GetByIdAsync(int advancePaymentId);
        Task<List<AdvancePayment>> GetAllByEmployeeAsync(int employeeId);
        Task UpdateAsync(AdvancePayment advancePayment);
        Task DeleteAsync(int advancePaymentId);  // soft delete

        // ----- AdvancePaymentInstallment CRUD -----
        Task CreateInstallmentsAsync(List<AdvancePaymentInstallment> installments);
        Task<List<AdvancePaymentInstallment>> GetInstallmentsByPaymentIdAsync(int advancePaymentId);
        Task UpdateInstallmentAsync(AdvancePaymentInstallment installment);
        Task DeleteInstallmentsByPaymentIdAsync(int advancePaymentId); // soft delete
        Task<List<AdvancePayment>> GetAllByEmployeeAsync(int employeeId, int companyId);
        Task<IEnumerable<int>> GetApproversByAdvancePaymentIdAsync(int advancePaymentId);
        Task UpdateAdvancePaymentStatusAsync(int advancePaymentId, int statusId);

        Task<AdvancePaymentInstallment?> GetInstallmentByIdAsync(int installmentId);
        Task UpdateAdvancePaymentBalanceAsync(int advancePaymentId, decimal amountRepaid, decimal balanceAmount, bool isFullyRepaid);
        Task<List<AdvancePayment>> GetPendingAdvancesByEmployeeAsync(int employeeId, int companyId, DateTime payrollDate);
        Task UpdateEmployeeSalaryLoanRepaymentAsync(int employeeId, int companyId, int month, int year, decimal loanAmount);
        Task MarkAdvanceAsActiveAsync(int advancePaymentId);



    }
}
