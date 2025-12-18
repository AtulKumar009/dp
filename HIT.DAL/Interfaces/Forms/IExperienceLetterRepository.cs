using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using HIT.DAL.Models.Forms.ExperienceLetterModel;
using HIT.DAL.Models.OD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IExperienceLetterRepository
    {
        Task<ExperienceLetter> AddAsync(ExperienceLetter entity, IDbTransaction? transaction = null);
        Task<ExperienceLetter?> GetByIdAsync(int id, int companyId);
        Task<List<ExperienceLetter>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }
}
