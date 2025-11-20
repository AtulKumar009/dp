using HIT.DAL.Models.Policy.Attendance;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.LatePolicy
{
    public interface ILatePolicyRepository
    {
        Task<int> CreateLatePolicyAsync(LatePolicyMaster latePolicy);
        Task<LatePolicyMaster?> GetLatePolicyByIdAsync(int policyId, int companyId);
        Task<LatePolicyMaster?> GetActiveLatePolicyForEmployeeAsync(int employeeId, DateTime attendanceDate, int companyId);

        // ✅ Use Model here
        Task<bool> UpdateLatePolicyAsync(LatePolicyMaster latePolicy, int companyId, int updatedBy);

        Task<bool> DeleteLatePolicyAsync(int policyId, int companyId);
        Task<bool> ToggleActiveStatusAsync(int policyId, bool isActive, int companyId);

        Task AssignPolicyToEmployeesAsync(int policyId, IEnumerable<int> employeeIds, int companyId);
        Task RemovePolicyFromEmployeesAsync(int policyId, IEnumerable<int> employeeIds, int companyId);
        Task<IEnumerable<LatePolicyMaster>> GetAllLatePoliciesWithDetailsAsync(int companyId);
        Task<LatePolicyMaster?> GetActiveLatePolicyByIdAsync(int latePolicyId, DateTime attendanceDate);
    }
}
