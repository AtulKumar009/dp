using HIT.Common.DTOs.Permission;
using HIT.Common.DTOs.RoleListMaster;
using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
namespace HIT.BLL.Interfaces
{
    public interface IPermissionService
    {
        Task<PermissionResponse> CreateOrUpdateAsync(PermissionRequest request);
        Task<List<PermissionResponse>> GetByAdminAsync(int adminUserId);
        Task<RolePermissionResponse> CreateRolePermissionAsync(RolePermissionCreateRequest request);
        Task<List<RolePermissionResponse>> GetRolePermissionsAsync(int roleId);
         Task<List<EmployeeModulePermission>> GetEmployeePermissionsAsync(int employeeId);
        Task<RolePermissionUpdateResponse> UpdateRolePermissionAsync(RolePermissionCreateRequest request);
        Task<bool> CanEmployeePerformAsync(int employeeId, int moduleId, string action);
    }
}
