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
    public class SalaryDeductionService : ISalaryDeductionService
    {
        private readonly IAdvancePaymentRepository _advancePaymentRepository;
        private readonly IStatusMasterRespository _statusMasterRepository;
        private readonly ILogger<SalaryDeductionService> _logger;

        public SalaryDeductionService(
            IAdvancePaymentRepository advancePaymentRepository,
            IStatusMasterRespository statusMasterRepository,
            ILogger<SalaryDeductionService> logger)
        {
            _advancePaymentRepository = advancePaymentRepository;
            _statusMasterRepository = statusMasterRepository;
            _logger = logger;
        }

        public async Task<List<DeductionResult>> ProcessMonthlyDeductionsAsync(int companyId, int payrollMonth, int payrollYear)
        {
            _logger.LogInformation($"Processing monthly deductions for CompanyId={companyId}, Month={payrollMonth}, Year={payrollYear}");

            var results = new List<DeductionResult>();
            var payrollDate = new DateTime(payrollYear, payrollMonth, 1);

            // ✅ Get all active advances with SalaryDeduction mode
            var allAdvances = await GetActiveAdvancesForDeductionAsync(companyId, payrollDate);

            var employeeGroups = allAdvances.GroupBy(a => a.EmployeeId);

            foreach (var group in employeeGroups)
            {
                var result = await ProcessSingleEmployeeDeductionAsync(group.Key, companyId, payrollDate);
                results.Add(result);
            }

            _logger.LogInformation($"✅ Processed {results.Count} employees, Total deductions: ₹{results.Sum(r => r.TotalDeducted):N2}");
            return results;
        }

        public async Task<DeductionResult> ProcessSingleEmployeeDeductionAsync(int employeeId, int companyId, DateTime payrollDate)
        {
            _logger.LogInformation($"Processing deductions for EmployeeId={employeeId}, PayrollDate={payrollDate:yyyy-MM}");

            var result = new DeductionResult
            {
                EmployeeId = employeeId,
                InstallmentsProcessed = 0,
                TotalDeducted = 0,
                Deductions = new List<InstallmentDeduction>()
            };

            // ✅ Get active advances for this employee
            var advances = await _advancePaymentRepository.GetAllByEmployeeAsync(employeeId, companyId);
            var activeAdvances = advances
                .Where(a => a.IsActive
                    && !a.IsFullyRepaid
                    && a.RepaymentMode == "SalaryDeduction")
                .ToList();

            result.TotalAdvances = activeAdvances.Count;

            int statusPaidId = await GetStatusIdAsync(companyId, "Paid");
            int statusDeductedId = await GetStatusIdAsync(companyId, "Deducted");  // Create this status if doesn't exist

            foreach (var advance in activeAdvances)
            {
                // ✅ Get pending installments due this month or earlier
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(advance.AdvancePaymentId);
                var dueInstallments = installments
                    .Where(i => i.IsActive
                        && (!i.PaidAmount.HasValue || i.PaidAmount.Value < i.InstallmentAmount)
                        && i.DueDate.Year <= payrollDate.Year
                        && i.DueDate.Month <= payrollDate.Month)
                    .OrderBy(i => i.InstallmentNumber)
                    .ToList();

                foreach (var installment in dueInstallments)
                {
                    decimal amountToDeduct = installment.InstallmentAmount - (installment.PaidAmount ?? 0);

                    // ✅ Update installment
                    installment.PaidAmount = installment.InstallmentAmount;
                    installment.PaidDate = payrollDate;
                    installment.StatusId = statusDeductedId;
                    installment.PaymentMethod = "SalaryDeduction";
                    installment.Comments = $"Auto-deducted from salary - {payrollDate:MMMM yyyy}";
                    installment.UpdatedOn = DateTime.UtcNow;

                    await _advancePaymentRepository.UpdateInstallmentAsync(installment);

                    result.Deductions.Add(new InstallmentDeduction
                    {
                        AdvancePaymentId = advance.AdvancePaymentId,
                        InstallmentId = installment.InstallmentId,
                        InstallmentNumber = installment.InstallmentNumber,
                        Amount = amountToDeduct,
                        DueDate = installment.DueDate
                    });

                    result.InstallmentsProcessed++;
                    result.TotalDeducted += amountToDeduct;

                    _logger.LogInformation($"✅ Deducted ₹{amountToDeduct:N2} for Installment #{installment.InstallmentNumber} of Advance #{advance.AdvancePaymentId}");
                }

                // ✅ Update advance payment balance
                if (result.Deductions.Any(d => d.AdvancePaymentId == advance.AdvancePaymentId))
                {
                    decimal totalDeducted = result.Deductions
                        .Where(d => d.AdvancePaymentId == advance.AdvancePaymentId)
                        .Sum(d => d.Amount);

                    decimal newAmountRepaid = (advance.AmountRepaid ?? 0) + totalDeducted;
                    decimal newBalance = advance.AdvancePaymentAmount - newAmountRepaid;
                    bool isFullyRepaid = newBalance <= 0;

                    await _advancePaymentRepository.UpdateAdvancePaymentBalanceAsync(
                        advance.AdvancePaymentId,
                        newAmountRepaid,
                        Math.Max(0, newBalance),
                        isFullyRepaid
                    );
                }
            }

            _logger.LogInformation($"✅ EmployeeId={employeeId}: Processed {result.InstallmentsProcessed} installments, Total: ₹{result.TotalDeducted:N2}");
            return result;
        }

        public async Task<List<PendingDeduction>> GetPendingDeductionsByEmployeeAsync(int employeeId, int companyId)
        {
            var advances = await _advancePaymentRepository.GetAllByEmployeeAsync(employeeId, companyId);
            var activeAdvances = advances
                .Where(a => a.IsActive
                    && !a.IsFullyRepaid
                    && a.RepaymentMode == "SalaryDeduction")
                .ToList();

            var pendingDeductions = new List<PendingDeduction>();

            foreach (var advance in activeAdvances)
            {
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(advance.AdvancePaymentId);
                var pending = installments
                    .Where(i => i.IsActive && (!i.PaidAmount.HasValue || i.PaidAmount.Value < i.InstallmentAmount))
                    .OrderBy(i => i.InstallmentNumber);

                foreach (var inst in pending)
                {
                    pendingDeductions.Add(new PendingDeduction
                    {
                        AdvancePaymentId = advance.AdvancePaymentId,
                        AdvanceType = advance.AdvancePaymentType,
                        InstallmentNumber = inst.InstallmentNumber,
                        InstallmentAmount = inst.InstallmentAmount,
                        DueDate = inst.DueDate,
                        TotalAdvanceAmount = advance.AdvancePaymentAmount,
                        RemainingBalance = advance.BalanceAmount
                    });
                }
            }

            return pendingDeductions;
        }

        private async Task<List<DAL.Models.AdvancePay.AdvancePayment>> GetActiveAdvancesForDeductionAsync(int companyId, DateTime payrollDate)
        {
            // This would need a repository method to get all company advances
            // For now, placeholder - you'd implement GetAllByCompanyAsync in repository
            return new List<DAL.Models.AdvancePay.AdvancePayment>();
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
