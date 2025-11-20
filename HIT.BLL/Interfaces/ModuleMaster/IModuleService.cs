using HIT.Common.DTOs.ModuleMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ModuleMaster
{
    public interface IModuleService
    {
        Task<ModuleModelResponse> CreateModuleAsync(ModuleModelRequest request);
        Task<IEnumerable<ModuleModelResponse>> GetAllModulesAsync();

    }
}
