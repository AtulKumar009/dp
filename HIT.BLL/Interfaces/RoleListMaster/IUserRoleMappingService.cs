using HIT.Common.DTOs.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.RoleListMaster
{
    public interface IUserRoleMappingService
    {
        Task<UserRoleMappingResponse> CreateUserRoleMappingAsync(UserRoleMappingRequest request);
        Task<List<UserRoleMappingResponse>> GetAllUserRoleMappingsAsync();

    }
}
