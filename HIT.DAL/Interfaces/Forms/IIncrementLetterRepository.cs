using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using HIT.DAL.Models.Forms.IncrementLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IIncrementLetterRepository
    {
        Task<IncrementLetter> AddAsync(IncrementLetter entity, IDbTransaction? transaction = null);
        Task<IncrementLetter?> GetByIdAsync(int id, int companyId);
        Task<List<IncrementLetter>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }

}