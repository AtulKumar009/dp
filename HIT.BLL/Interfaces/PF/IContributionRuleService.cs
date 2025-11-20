using HIT.Common.DTOs.PF.ContributionRule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.PF
{
    public interface IContributionRuleService
    {
        Task<List<ContributionRuleResponse>> GetAllContributionRulesAsync();
        Task<ContributionRuleResponse?> GetContributionRuleByIdAsync(int contributionRuleId);
        Task<ContributionRuleResponse> CreateContributionRuleAsync(ContributionRuleRequest request);
      //  Task<ContributionRuleUpdateResponse> UpdateContributionRuleAsync(ContributionRuleUpdateRequest request);
      Task<ContributionRuleUpdateResponse> UpdateContributionRuleAsync(int contributionRuleId, ContributionRuleUpdateRequest request);
    }
}
