using HIT.DAL.Models.Forms.PromotionLetterModel;
using HIT.DAL.Models.Forms.RelievingLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IRelievingLetterRepository
    {
        Task<RelievingLetter> AddAsync(RelievingLetter entity, IDbTransaction? transaction = null);
        Task<RelievingLetter?> GetByIdAsync(int id, int companyId);
        Task<List<RelievingLetter>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }
}
