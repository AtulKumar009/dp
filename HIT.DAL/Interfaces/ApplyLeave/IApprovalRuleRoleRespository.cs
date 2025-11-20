using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApplyLeave
{
    public interface IApprovalRuleRoleRespository
    {
        Task<int> CreateApprovalRuleRopeAync(ApprovalRuleRole approvalRuleRole);
        Task<IEnumerable<ApprovalRuleRole>> GetAllApprovalRuleRolesAsync(int companyId);
        Task<ApprovalRuleRole?> GetByRoleIdAsync(int roleId, int companyId);
        Task<ApprovalRuleRole> GetRuleByApproverIdAsync(int approverId, int companyId);
        Task<IEnumerable<ApprovalRuleRole>> GetRuleRolesByRuleIdAsync(int ruleId, int companyId);
        Task<ApprovalRuleRole?> GetRuleByRequestTypeAsync(int requestTypeId, int companyId);


    }
}
