using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IConfirmationLetterRepository
    {
        Task<ConfirmationLetter?> GetConfirmationLetterByIdAsync(int confirmationId, int companyId);
        Task<List<ConfirmationLetter>> GetAllConfirmationLettersAsync(int companyId);
        Task<int> CreateConfirmationLetterAsync(ConfirmationLetter confirmationLetter);
    }
}
