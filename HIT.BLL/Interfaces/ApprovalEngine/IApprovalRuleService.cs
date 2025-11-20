using HIT.Common.DTOs.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ApprovalEngine
{
    public interface IApprovalRuleService
    {
        Task<ApprovalRuleResponse>CreateApprovalRuleAsync(ApprovalRuleRequest request);
        Task<List<ApprovalRuleResponse>> GetAllAprovalRuleAsync();
    }
}
