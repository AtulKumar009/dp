using HIT.Common.DTOs.SalaryStruct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.SalaryStruct
{
    public interface IDynamicSalaryRuleService
    {
        // Create a new rule along with its components
        Task<DynamicComponentSalaryRuleResponse> CreateFullRuleAsync(DynamicComponentSalaryRuleRequest request);

        // Update an existing rule and its components
        Task<DynamicComponentSalaryRuleResponse> UpdateFullRuleAsync(int ruleId, DynamicComponentSalaryRuleRequest request);

        // Get all rules for a company
        Task<List<DynamicComponentSalaryRuleResponse>> GetAllAsync();

        // Get a single rule by ID and company
        Task<DynamicComponentSalaryRuleResponse?> GetByIdAsync(int ruleId);
    }
}
