using HIT.Common.DTOs.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Compliance
{

    public interface IComplianceRuleDetailService
    {
        Task<ComplianceRuleDetailResponseDto> CreateComplianceRuleAsync(ComplianceRuleDetailRequestDto model);
        Task<ComplianceRuleDetailResponseDto> UpdateComplianceRuleAsync(int id, ComplianceRuleDetailRequestDto model);
        Task<IEnumerable<ComplianceRuleDetailResponseDto>> GetAllComplianceRulesAsync();
        Task<ComplianceRuleDetailResponseDto> GetComplianceRuleByIdAsync(int id);
        Task<bool> DeleteComplianceRuleDetailAsync(int complianceRuleDetailId);



    }
}
