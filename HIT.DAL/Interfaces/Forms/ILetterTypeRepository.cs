using HIT.DAL.Models.Forms;
using System.Data;

public interface ILetterTypeRepository
{
    Task<List<LetterTypeMaster>> GetAllAsync(int companyId);
    Task<LetterTypeMaster?> GetByIdAsync(
    int id,
    int companyId,
    IDbTransaction? transaction = null
);
    Task<LetterTypeMaster> AddAsync(LetterTypeMaster entity, IDbTransaction? transaction = null);
    Task<LetterTypeMaster?> UpdateAsync(LetterTypeMaster entity, IDbTransaction? transaction = null);
    Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    Task<LetterTypeMaster?> GetByNameAsync(string letterType, int companyId, IDbTransaction? transaction = null);
}