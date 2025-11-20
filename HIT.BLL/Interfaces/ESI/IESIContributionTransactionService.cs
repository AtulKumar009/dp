using HIT.Common.DTOs.ESI;
using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ESI
{
    public interface IESIContributionTransactionService
    {
        Task<List<GetESIContributionTransactionResponse>> GetAllESIContributionTransactionsAsync();
        Task<ESIContributionTransactionResponse> GetESIContributionTransactionsByIDAsync(int ContributionId);
        Task<ESIContributionTransactionResponse> CreateESIContributionTransactionsAsync(ESIContributionTransactionRequest request);
        Task<byte[]> ExportESIStatementExcelAsync(int month, int year);

    }
}
