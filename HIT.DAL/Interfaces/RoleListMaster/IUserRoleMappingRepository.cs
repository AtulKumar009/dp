using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.RoleListMaster
{
    public interface IUserRoleMappingRepository
    {
        Task <int>CreateUserRoleMappingAsync (UserRoleMapping userRoleMapping);
        Task<IEnumerable<UserRoleMapping>> GetAllUserRoleMappingsAsync();
    }
}
