using HIT.DAL.Models;
using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IPermissionRepository
    {
        Task<int> CreateAsync(Permission permission);
        Task<bool> UpdateAsync(Permission permission);
        Task<List<Permission>> GetByAdminIdAsync(int adminUserId);
        Task<Permission?> GetByAdminIdAndModuleAsync(int adminUserId, int moduleId);
        Task<int> CreateRolePermissionAsync(RolePermission rolePermission);
        Task<bool> UpdateRolePermissionAsync(RolePermission rolePermission);
        Task<RolePermission?> GetRolePermissionAsync(int roleId, int moduleId, int companyId);
        Task<List<RolePermission>> GetRolePermissionsByRoleIdAsync(int roleId, int companyId);
        // Fetch all RolePermissions for an employee via their role mapping
Task<List<RolePermission>> GetPermissionsByEmployeeIdAsync(int employeeId, int companyId);

    }
}
