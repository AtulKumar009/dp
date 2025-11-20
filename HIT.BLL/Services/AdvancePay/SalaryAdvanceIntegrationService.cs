using HIT.BLL.Interfaces.AdvancePay;
using HIT.DAL.Interfaces.AdvancePay;
using HIT.DAL.Interfaces.StatusMaster;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.AdvancePay
{
    public class SalaryAdvanceIntegrationService : ISalaryAdvanceIntegrationService
    {
        private readonly IAdvancePaymentRepository _advancePaymentRepository;
        private readonly IStatusMasterRespository _statusMasterRepository;
        private readonly ILogger<SalaryAdvanceIntegrationService> _logger;

        public SalaryAdvanceIntegrationService(
            IAdvancePaymentRepository advancePaymentRepository,
            IStatusMasterRespository statusMasterRepository,
            ILogger<SalaryAdvanceIntegrationService> logger)
        {
            _advancePaymentRepository = advancePaymentRepository;
            _statusMasterRepository = statusMasterRepository;
            _logger = logger;
        }

        /// <summary>
        /// Calculate total loan deduction for an employee for a specific month/year
        /// This amount will be used in LoanRepayment field in both CalculatedSalary and SalaryDetails
        /// </summary>
        public async Task<decimal> CalculateLoanDeductionAsync(int employeeId, int companyId, int month, int year)
        {
            _logger.LogInformation($"Calculating loan deduction for EmployeeId={employeeId}, Month={month}, Year={year}");

            var payrollDate = new DateTime(year, month, 1);

            // ✅ Get all pending advances for this employee
            var pendingAdvances = await _advancePaymentRepository.GetPendingAdvancesByEmployeeAsync(
                employeeId,
                companyId,
                payrollDate
            );

            decimal totalDeduction = 0;

            foreach (var advance in pendingAdvances)
            {
                // ✅ Get installments due for this month
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(advance.AdvancePaymentId);

                var dueInstallments = installments
                    .Where(i => i.IsActive
                        && (!i.PaidAmount.HasValue || i.PaidAmount.Value < i.InstallmentAmount)
                        && i.DueDate.Year == year
                        && i.DueDate.Month == month)
                    .ToList();

                foreach (var installment in dueInstallments)
                {
                    decimal amountDue = installment.InstallmentAmount - (installment.PaidAmount ?? 0);
                    totalDeduction += amountDue;

                    _logger.LogInformation(
                        $"AdvanceId={advance.AdvancePaymentId}, " +
                        $"Installment #{installment.InstallmentNumber}, " +
                        $"Amount=₹{amountDue:N2}"
                    );
                }
            }

            _logger.LogInformation($"✅ Total loan deduction for Employee={employeeId}: ₹{totalDeduction:N2}");
            return totalDeduction;
        }

        /// <summary>
        /// Process deductions and mark installments as paid
        /// Call this AFTER salary is confirmed/paid
        /// </summary>
        public async Task ProcessAdvanceDeductionsAndUpdateSalaryAsync(int employeeId, int companyId, int month, int year)
        {
            _logger.LogInformation($"Processing advance deductions for EmployeeId={employeeId}, Month={month}, Year={year}");

            var payrollDate = new DateTime(year, month, 1);

            // ✅ Get statuses
            int statusDeductedId = await GetStatusIdAsync(companyId, "Deducted");

            // ✅ Get all pending advances
            var pendingAdvances = await _advancePaymentRepository.GetPendingAdvancesByEmployeeAsync(
                employeeId,
                companyId,
                payrollDate
            );

            foreach (var advance in pendingAdvances)
            {
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(advance.AdvancePaymentId);

                var dueInstallments = installments
                    .Where(i => i.IsActive
                        && (!i.PaidAmount.HasValue || i.PaidAmount.Value < i.InstallmentAmount)
                        && i.DueDate.Year == year
                        && i.DueDate.Month == month)
                    .OrderBy(i => i.InstallmentNumber)
                    .ToList();

                decimal totalDeductedForAdvance = 0;

                foreach (var installment in dueInstallments)
                {
                    decimal amountDue = installment.InstallmentAmount - (installment.PaidAmount ?? 0);

                    // ✅ Update installment
                    installment.PaidAmount = installment.InstallmentAmount;
                    installment.PaidDate = payrollDate;
                    installment.StatusId = statusDeductedId;
                    installment.PaymentMethod = "SalaryDeduction";
                    installment.Comments = $"Deducted from salary - {payrollDate:MMMM yyyy}";
                    installment.UpdatedOn = DateTime.UtcNow;

                    await _advancePaymentRepository.UpdateInstallmentAsync(installment);

                    totalDeductedForAdvance += amountDue;

                    _logger.LogInformation(
                        $"✅ Deducted ₹{amountDue:N2} from salary for " +
                        $"AdvanceId={advance.AdvancePaymentId}, Installment #{installment.InstallmentNumber}"
                    );
                }

                // ✅ Update advance payment balance
                if (totalDeductedForAdvance > 0)
                {
                    decimal newAmountRepaid = (advance.AmountRepaid ?? 0) + totalDeductedForAdvance;
                    decimal newBalance = advance.AdvancePaymentAmount - newAmountRepaid;
                    bool isFullyRepaid = newBalance <= 0;

                    await _advancePaymentRepository.UpdateAdvancePaymentBalanceAsync(
                        advance.AdvancePaymentId,
                        newAmountRepaid,
                        Math.Max(0, newBalance),
                        isFullyRepaid
                    );

                    _logger.LogInformation(
                        $"✅ Updated AdvanceId={advance.AdvancePaymentId}, " +
                        $"Repaid=₹{newAmountRepaid:N2}, Balance=₹{newBalance:N2}, " +
                        $"FullyRepaid={isFullyRepaid}"
                    );
                }
            }
        }

        private async Task<int> GetStatusIdAsync(int companyId, string statusName)
        {
            var statuses = await _statusMasterRepository.GetAllStatusesAsync(companyId);
            var status = statuses.FirstOrDefault(s =>
                s.StatusName.Equals(statusName, StringComparison.OrdinalIgnoreCase));

            if (status == null)
                throw new InvalidOperationException($"Status '{statusName}' not found for company {companyId}.");

            return status.StatusId;
        }
    }
}
