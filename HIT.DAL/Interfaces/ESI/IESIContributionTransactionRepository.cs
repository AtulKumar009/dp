using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ESI
{
    public interface IESIContributionTransactionRepository
    {
      //  Task<List<ESIContributionTransaction>> GetAllESIContributionTransactionAsync(int companyId);

        Task<ESIContributionTransaction?> GetESIContributionTransactionByIdAsync(int contributionId, int companyId);

        Task<int> CreateESIContributionTransactionAsync(ESIContributionTransaction transaction);

        Task<int> UpdateESIContributionTransactionAsync(ESIContributionTransaction transaction);
        Task<List<ESIContributionReportModel>> GetESIContributionReportAsync(int companyId, int month, int year);
        Task<List<GetESIContributionTransaction>> GetAllESIContributionTransactionsAsync(int companyId);
    }
}
