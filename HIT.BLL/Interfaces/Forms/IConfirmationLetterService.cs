using HIT.BLL.DTOs.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IConfirmationLetterService
    {
        // Create a confirmation letter
       

        // Get a confirmation letter by its ID
        Task<ConfirmationLetterResponse?> GetConfirmationLetterByIdAsync(int confirmationId);

        // Get all confirmation letters for the current company
        Task<List<ConfirmationLetterResponse>> GetAllConfirmationLettersAsync();

        Task<ConfirmationLetterResponse> CreateConfirmationLetterAsync(ConfirmationLetterRequest request);
    }
}
