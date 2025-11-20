using HIT.DAL.Models.ModuleMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ModuleMaster
{
    public interface IModuleRepository
    {
        Task<int> CreateAsync(ModuleModel module);
        Task<IEnumerable<ModuleModel>> GetAllAsync(int companyId);
        Task<ModuleModel?> GetByIdAsync(int moduleId);


    }
}
