using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.AttendancePolicy
{
    public interface IAttendancePolicyRepository
    {
        Task <int> CreateAttendancePolicyAsync(AttendancePolicyMaster model);
        Task<AttendancePolicyMaster?> GetPolicyByEmployeeAsync(int companyId, int employeeId);
        Task<IEnumerable<AttendancePolicyMaster>> GetAllAttendancePoliciesAsync(int companyId);

        Task<AttendancePolicyMaster?> GetAttendecPolicyByIdAsync(int attendancePolicyId, int companyId);

        Task<EmployeeAttendancePolicyMapping?> GetPolicyByIdAsync(int attendancePolicyId, int companyId);
        Task<IEnumerable<EmployeeAttendancePolicyMapping>> GetAllPoliciesByEmployeeAsync(int companyId, int employeeId);
        Task<List<EmployeePolicyModel>> GetEmployeePolicyListAsync(int compnayId);
        Task<bool> UpdateAttendancePolicyAsync(AttendancePolicyMaster model);


    }
}
