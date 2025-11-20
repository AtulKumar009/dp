using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.PF
{
    public interface IPFTransactionRepository
    {
        Task<PFTransaction?> GetPFTransactionByIdAsync(int PFTransactionId , int companyId );
        Task<List<PFTransaction>> GetAllPFTransactionsAsync(int companyId);
         Task<int>CreatePfTransactionAsync(PFTransaction transaction);
        Task<int> UpdatePFTransactionAsync(PFTransaction transaction);
        Task AddContributionsAsync(int transactionId, List<PFTransactionContribution> contributions);
        Task<List<PFTransactionContribution>> GetContributionsByTransactionIdAsync(int transactionId);
        Task<int> UpdatePFTransactionAsync1(PFTransaction transaction, List<string> changedFields);

    }
}
