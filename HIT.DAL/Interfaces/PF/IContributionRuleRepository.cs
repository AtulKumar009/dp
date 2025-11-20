using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.PF
{
    public interface IContributionRuleRepository
    {

        Task<int> CreateContributionRules(ContributionRule contributionRule);
        Task<ContributionRule> GetContributionRuleById(int ContributionRuleId , int CompanyId);
        Task<IEnumerable<ContributionRule>> GetAllContributionRulesAsync (int companyId);
        Task<bool> UpdateContributionRuleAsync(ContributionRule contributionRule);
    }
}
