using HIT.BLL.DTOs.Forms;
using HIT.Common.DTOs.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IConfirmationLetterService
    {
        Task<ConfirmationLetterResponse> CreateAsync(
             ConfirmationLetterRequest dto,
             string? pdfUrl);

        Task<ConfirmationLetterResponse?> GetByIdAsync(int id);
        Task<List<ConfirmationLetterResponse>> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}
