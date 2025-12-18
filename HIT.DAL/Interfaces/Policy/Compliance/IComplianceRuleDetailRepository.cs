using HIT.DAL.Models.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance.HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Compliance
{
    public interface IComplianceRuleDetailRepository
    {
        Task<int> CreateComplianceAsync(ComplianceRuleDetail model);
        Task<ComplianceRuleDetail> UpdateComplianceAsync(ComplianceRuleDetail model);
        Task<IEnumerable<ComplianceRuleDetail>> GetAllComplianceRulesAsync(int companyId);
        Task<ComplianceRuleDetail?> GetComplianceRuleByIdAsync(int id,int companyId);
        Task<bool> DeleteComplianceRuleDetailAsync(int complianceRuleDetailId, int companyId);



    }
}
