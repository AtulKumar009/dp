using HIT.Common.DTOs.Policy.LatePolicy;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Late_Policy
{
    public interface ILatePolicyService
    {
        Task<LatePolicyMasterResponse> CreateLatePolicyAsync(LatePolicyMasterRequest latePolicy);
        Task<LatePolicyMasterResponse?> GetLatePolicyByIdAsync(int policyId);
        Task<IEnumerable<LatePolicyMasterResponse>> GetAllLatePoliciesAsync();
        Task<LatePolicyMasterResponse?> GetLatePolicyForEmployeeAsync(int employeeId, DateTime attendanceDate);
        Task<bool> UpdateLatePolicyAsync(int policyId, LatePolicyMasterRequest updatedPolicy);
        Task<bool> DeleteLatePolicyAsync(int policyId);
        Task<bool> ToggleActiveStatusAsync(int policyId, bool isActive);
        Task<LatePolicyMasterResponse?> GetLatePolicyByIdAsync(int latePolicyId, DateTime attendanceDate);
    }
}
