using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IOfferLetterRepository
    {
        Task<OfferLetter> AddAsync(OfferLetter entity, IDbTransaction? transaction = null);
        Task<OfferLetter?> GetByIdAsync(int id, int companyId);
        Task<List<OfferLetter>> GetAllAsync(int companyId);
        Task<OfferLetter?> UpdateAsync(OfferLetter entity, IDbTransaction? transaction = null);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }
}
