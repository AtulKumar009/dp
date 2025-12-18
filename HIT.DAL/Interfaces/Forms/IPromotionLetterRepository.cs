using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.PromotionLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IPromotionLetterRepository
    {
        Task<PromotionLetter> AddAsync(PromotionLetter entity, IDbTransaction? transaction = null);
        Task<PromotionLetter?> GetByIdAsync(int id, int companyId);
        Task<List<PromotionLetter>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }
}
