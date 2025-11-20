using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ESI
{
    public interface IESIPaymentTransactionRepository
    {
        Task<List<ESIPaymentTransaction>> GetAllESIPaymentTransactionAsync(int companyId);
        Task<ESIPaymentTransaction?> GetESIPaymentTransactionByIdAsync(int PaymentId, int companyId);
        Task<int> CreateESIPaymentTransactionAsync(ESIPaymentTransaction eSIPaymentTransaction);
    }
}
