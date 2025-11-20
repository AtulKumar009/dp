using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.AttendancePolicy
{
    public interface IEmployeeAttendancePolicyMappingRepository
    {
        Task<int> AssignPolicyToEmployeeAsync(int employeeId, int policyId, int companyId, int createdBy, DateTime effectiveFrom, DateTime? effectiveTo);
        Task<int?> GetActivePolicyIdForEmployeeAsync(int employeeId, int companyId, DateTime punchDate);
     // Task<List<EmployeeAttendancePolicyMapping>> GetPoliciesByEmployeeAsync(int employeeId, int companyId);
        Task<bool> RemovePolicyFromEmployeeAsync(int employeeId, int policyId, int companyId);
        Task<IEnumerable<EmployeeAttendancePolicyMapping>> GetPoliciesByEmployeeAsync(int employeeId, int companyId);
        
        }
}
