using HIT.Common.DTOs.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.RoleListMaster
{
    public interface IRoleService
    {
        Task<RoleListResponse> CreateRoleAsync(RoleListRequest model);
        Task<List<RoleListResponse>> GetAllRolesAsync();

    }
}
