using HIT.Common.DTOs.Leave_Policy;
using HIT.DAL.Models.Leave_Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Leave_Policy
{
    public interface ILeavePolicyService
    {
        Task<LeavePolicyResponse> CreateLeavePolicyAsync(LeavePolicyCreateRequest request);
        Task<LeavePolicyResponse?> GetLeavePolicyByIdAsync(int leavePolicyId);
        Task<List<LeavePolicyResponse>> GetAllLeavePoliciesAsync();
        Task<LeavePolicyResponse> UpdateLeavePolicyAsync(int leavePolicyId, LeavePolicyCreateRequest request);
        Task<bool> UpdateLeavePolicyStatusAsync(int leavePolicyId, bool isActive);


    }
}
