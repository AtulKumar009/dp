using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.AttendancePolicy
{
    public interface IAttendancePolicyService
    {
        Task<AttendancePolicyResponse> CreateAttendencePolicyAsync(AttendancePolicyRequest dto);
        Task<List<AttendancePolicyResponse>> GetAttendancePolicyResponsesAsync();
        Task<IEnumerable<EmployeeAttendancePolicyMapping>> GetAllPoliciesByEmployeeAsync( int employeeId);

        Task<List<EmployeePolicyDTO>> GetEmployeePolicyListAsync();
        Task<bool> UpdateAttendancePolicyAsync(AttendancePolicyUpdateRequest dto, int attendancePolicyId);


    }
}
