using HIT.Common.DTOs.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.RoleListMaster
{
    public interface IEmployeeRoleMappingService
    {
        Task<EmployeeRoleMappingResposne> CreateEmployeeRoleMappingAsync(EmployeeRoleMappingRequest model);
        Task<List<EmployeeRoleMappingResposne>> GetAllEmployeeRoleMappingsByEmployeeAsync();
        Task<List<EmployeeRoleMappingResposne>> GetAllEmployeeRoleMappingsByEmployeeIdAsync(int employeeId);

        Task<List<EmployeeRoleMappingResposne>> GetEmployeesByRoleAsync(int roleId, int companyId);
        Task<List<ApprovalRuleApproverResponse>> GetAllApproversAsync();
    }
}
