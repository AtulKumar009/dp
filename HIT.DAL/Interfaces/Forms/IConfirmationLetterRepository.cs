using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IConfirmationLetterRepository
    {
        Task<ConfirmationLetter> AddAsync(ConfirmationLetter entity, IDbTransaction? transaction = null);
        Task<ConfirmationLetter?> GetByIdAsync(int id, int companyId);
        Task<List<ConfirmationLetter>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }
}
