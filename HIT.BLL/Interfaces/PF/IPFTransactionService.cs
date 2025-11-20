using HIT.Common.DTOs.PF;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.PF
{
    public interface IPFTransactionService
    {
        Task<PFTransactionResponse> CreatePfTransactionAsync(PFTransactionRequest request);
        Task<updatePFTransactionResponse> UpdatePFTransactionAsync(UpdatePFTransactionRequest request);
        Task<GetPFTransactionResponse?> GetPfTransactionByIdAsync(int PFTransactionId);
        Task<List<GetPFTransactionResponse>> GetAllPFTransactionsAsync();
        Task AddContributionsAsync(int transactionId, List<ContributionByAccountDto> contributions);

        // ✅ New method for status update only
        Task<updatePFTransactionResponse> ChangeTransactionStatusAsync(int pfTransactionId, string newStatusCode);

        Task<byte[]> GeneratePFSubmissionFileAsync(DateTime payrollMonth);
    }
}
