using HIT.DAL.Models.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface ILetterMasterRepository
    {
        Task<List<LetterMaster>> GetAllAsync(int companyId);
        Task<LetterMaster?> GetByIdAsync(int id, int companyId);
        Task<LetterMaster> AddAsync(LetterMaster entity, IDbTransaction? transaction = null);
        Task<LetterMaster?> UpdateAsync(LetterMaster entity, IDbTransaction? transaction = null);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
        Task<List<LetterMaster>> GetByFiltersAsync(
            int companyId,
            string? letterType,
            int? month,
            string? searchText
        );
    }
}
