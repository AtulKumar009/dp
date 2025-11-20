using HIT.Common.DTOs.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Compliance
{
    public interface IPaymentAdjustmentService
    {

        Task<PaymentAdjustmentResponse> CreatePaymentAdjustmentAsync(PaymentAdjustmentRequest dto);
  
        Task<PaymentAdjustmentResponse> UpdatePaymentAdjustmentAsync(int id, PaymentAdjustmentRequest dto);
        Task<IEnumerable<PaymentAdjustmentResponse>> GetAllPaymentAdjustmentAsync();
        Task<PaymentAdjustmentResponse> GetPaymentAdjustmentByIdAsync(int id);
    
    
    }
}
