using HIT.DAL.Models.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface ILetterOfIntentRepository
    {
        Task<LetterOfIntent> AddAsync(LetterOfIntent entity, IDbTransaction? transaction = null);
        Task<LetterOfIntent?> GetByIdAsync(int id, int companyId);
        Task<List<LetterOfIntent>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
        Task<bool> AcceptAsync(int id, int companyId, int updatedBy, DateTime acceptedDate,IDbTransaction? transaction=null);
    }
}
