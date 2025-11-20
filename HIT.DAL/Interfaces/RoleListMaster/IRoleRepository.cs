using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.RoleListMaster
{
    public interface IRoleRepository
    {
       Task<int> CreateRoleAsync(RoleList model);
        Task<IEnumerable<RoleList>> GetAllRolesAsync(int companyId);
    }
}
