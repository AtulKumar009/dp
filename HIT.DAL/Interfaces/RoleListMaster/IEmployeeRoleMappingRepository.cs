using HIT.DAL.Models.ApprovalEngine;
using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.RoleListMaster
{
    public interface IEmployeeRoleMappingRepository
    {
        Task<int> CreateEmployeeRoleMappingAsync(EmployeeRoleMapping employeeRoleMapping);
        Task<IEnumerable<EmployeeRoleMapping>> GetAllEmployeeRoleMappingsAsync(int companyId);
        Task<List<EmployeeRoleMapping>> GetEmployeesByRoleAsync(int roleId, int companyId);
        Task<IEnumerable<(ApprovalRule rule, ApprovalRuleRole ruleRole, EmployeeRoleMapping emp)>>GetAllApprovalMappingsAsync(int companyId);
        Task<IEnumerable<EmployeeRoleMapping>> GetAllEmployeeRoleMappingsByEmployeeIdAsync(int employeeId, int companyId);
    }
}