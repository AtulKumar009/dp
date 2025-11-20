using HIT.DAL.Models.Forms.ExperienceLetterModel;
using HIT.DAL.Models.OD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IExperienceLetterRepository
    {
       // Task<ExperienceLetter?> GetExperienceLetterById(int ExperienceLetterId, int companyId);
        Task<List<ExperienceLetter>> GetAllExperienceLetterAsync(int companyId);
        Task<int> CreateExperienceLetterAsync(ExperienceLetter experienceLetter);
            Task<ExperienceLetter> GetExperienceLetterByIdAsync(int ExperienceLetterId, int companyId);
    }
}
