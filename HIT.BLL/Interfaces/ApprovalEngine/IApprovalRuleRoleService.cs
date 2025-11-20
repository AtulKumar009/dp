using HIT.Common.DTOs.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ApprovalEngine
{
    public interface IApprovalRuleRoleService
    {
        Task<ApprovalRuleRoleResponse>CreateApprovalRuleRoleAsync(ApprovalRuleRoleRequest request);
        Task<List<ApprovalRuleRoleResponse>> GetAllAprovalRuleAsync();
    }
}
