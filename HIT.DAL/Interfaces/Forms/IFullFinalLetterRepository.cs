using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using HIT.DAL.Models.Forms.FullFinalLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IFullFinalLetterRepository
    {
        Task<FullFinalLetter> AddAsync(FullFinalLetter entity, IDbTransaction? transaction = null);
        Task<FullFinalLetter?> GetByIdAsync(int id, int companyId);
        Task<List<FullFinalLetter>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }
}
