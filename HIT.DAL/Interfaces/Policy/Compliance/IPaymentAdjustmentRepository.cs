using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Compliance
{
    public interface IPaymentAdjustmentRepository
    {
        Task<int> CreatePaymentAdjustmentAsync (PaymentAdjustmentMaster model);

        Task<(int Id , string Status)> UpdatePaymentAdjustmentAsync(PaymentAdjustmentMaster model);

        Task<IEnumerable<PaymentAdjustmentMaster>> GetAllPaymentAdjustmentAsync(int companyId);
        Task<PaymentAdjustmentMaster> GetPaymentAdjustmentByIdAsync(int id, int companyId);
    }
}
