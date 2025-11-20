using HIT.Common.DTOs.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ESI
{
    public interface IESIRuleService
    {
        Task<List<ESIRuleResponse>> GetAllESIRulesAsync();
        Task<ESIRuleResponse?> GetESIRuleByIdAsync(int ruleId);
        Task<ESIRuleResponse>CreateESIRuleAsync(ESIRuleRequest request);
        
    }
}
