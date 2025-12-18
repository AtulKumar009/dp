using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface ILetterMasterService
    {
        Task<LetterMaster> AddLetterAsync(LetterMaster entity, IDbTransaction? transaction = null);
        Task<LetterMaster?> GetByIdAsync(int id);
        Task<List<LetterMaster>> GetAllAsync();
        Task<List<LetterMaster>> GetByFiltersAsync(string? letterType, int? month, string? searchText);
        Task<LetterMaster?> UpdateLetterAsync(LetterMaster entity, IDbTransaction? transaction = null);
        Task<bool> DeleteLetterAsync(int id, IDbTransaction? transaction = null);
    }
}
