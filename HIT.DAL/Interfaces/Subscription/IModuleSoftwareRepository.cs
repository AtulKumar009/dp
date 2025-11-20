using HIT.DAL.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Subscription
{
    public interface IModuleSoftwareRepository
    {
        Task<ModuleServices> CreateModuleAsync(ModuleServices module);
        Task<List<ModuleServices>> GetAllModulesAsync();                 // ← List
        Task<List<ModuleServices>> GetModulesByIdAsync(int ModuleId ); // ← List
        Task<ModuleServices> UpdateModuleAsync(ModuleServices module);
        Task<List<ModuleServices>> GetModulesByIdsAsync(List<int> moduleIds);
        Task<List<ModuleServices>> GetModulesByCompanyAsync(int? companyId);
    }
}
