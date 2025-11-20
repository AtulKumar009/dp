using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.PF
{
    public interface IPFSettingsRepository
    {

        Task<PFSettings?> GetPFSettingsByIdAsync(int PFSettingsId, int companyId);
        Task<List<PFSettings>> GetAllPFSettingsAsync(int companyId);
        Task<int> CreatePFSettingsAsync(PFSettings  createPf);
        Task<int> UpdatePFSettingsAsync(PFSettings UpdatePf);
        Task<PFSettings?> GetActiveSettingsAsync(int companyId, DateTime payrollMonth);
    }
}
