using HIT.Common.DTOs.AdvancePay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.AdvancePay
{
    public interface IAdvancePaymenService
    {

        
        Task<AdvancePaymentResponse> CreateAdvancePaymnetAsync(AdvancePaymentRequest request);
      //  Task<List<AdvancePaymentResponse>> GetAllAdvancePaymnetAsync();
      //  Task<List<AdvancePaymentInstallmentResponse>> GetAllAdcancePaymnetByEmployeeIdAsync(int ? employeeId);
        Task<List<AdvancePaymentResponse>> GetAllAdvancePaymentByEmployeeIdAsync(int? employeeId);
        Task<List<int>> GetApproversByAdvancePaymentIdAsync(int advancePaymentId);

        Task<PaymentResponse> PayInstallmentAsync(PayInstallmentRequest request);
        Task<PaymentResponse> PayAdvanceAsync(PayAdvanceRequest request);
        Task<AdvancePaymentResponse> GetAdvancePaymentDetailsAsync(int advancePaymentId);
        Task<decimal> GetMonthlyLoanDeductionAsync(int employeeId, int companyId, int month, int year);
        Task UpdateSalaryLoanRepaymentAsync(int employeeId, int companyId, int month, int year);


    }

}
