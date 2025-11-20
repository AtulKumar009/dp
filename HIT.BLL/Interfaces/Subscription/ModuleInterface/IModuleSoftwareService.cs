using HIT.Common.DTOs.Subscription.ModuelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Subscription.ModuleInterface
{
    public interface IModuleSoftwareService
    {
        Task<ModuleSoftwareResponse> CreateModuleSoftwareAsync(ModuleSoftwareRequest request, bool isGlobal = false);
        Task<List<ModuleSoftwareResponse>> GetByModuleIdAsync(int moduleId);
        Task<List<ModuleSoftwareResponse>> GetByModuleIdsAsync(List<int> moduleIds);
        Task<List<ModuleSoftwareResponse>> GetAllModuleSoftwaresAsync();
        Task<ModuleSoftwareResponse> UpdateModuleSoftwareAsync(int moduleSoftwareId, ModuleSoftwareRequest moduleSoftwareRequest);
        Task<List<ModuleSoftwareResponse>> GetAllModulesForUserAsync();

    }
}
