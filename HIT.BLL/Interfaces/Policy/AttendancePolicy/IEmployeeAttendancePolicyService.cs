using HIT.Common.DTOs.Policy.AttendancePolicy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.AttendancePolicy
{
    public interface IEmployeeAttendancePolicyService
    {
        
        Task<int> AssignPolicyToEmployeeAsync(AssignPolicyRequestDto dto);

       
        Task<int?> GetActivePolicyIdForEmployeeAsync(EmployeeActivePolicyRequestDto dto);

        
        Task<bool> RemovePolicyFromEmployeeAsync(RemovePolicyRequestDto dto);

      
           Task<EmployeePolicyMappingListResponseDto> GetPoliciesByEmployeeAsync(int employeeId);
        Task<byte[]> ExportEmployeePoliciesAsync();
        Task<EmployeePolicyImportSummary> ImportEmployeePolicyAsync(Stream fileStream);
    }
}
