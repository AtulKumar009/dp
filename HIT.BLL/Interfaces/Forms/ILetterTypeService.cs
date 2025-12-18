using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface ILetterTypeService
    {
        Task<List<LetterTypeMaster>> GetAllAsync();
        Task<LetterTypeMaster?> GetByIdAsync(int id);
        Task<LetterTypeMaster> AddAsync(LetterTypeMaster entity, IDbTransaction? transaction = null);
        Task<LetterTypeMaster?> UpdateAsync(LetterTypeMaster entity, IDbTransaction? transaction = null);
        Task<bool> DeleteAsync(int id, IDbTransaction? transaction = null);
    }
}
