using HIT.DAL.Models.SalaryStruct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.SalaryStruct
{
    public interface IDynamicSalaryRuleRepository
    {
        Task<int> CreateFullRuleAsync(DynamicComponentSalaryRule rule);
        Task<bool> UpdateFullRuleAsync(DynamicComponentSalaryRule rule, List<SalaryComponentConfig> components);
        Task<List<DynamicComponentSalaryRule>> GetAllAsync(int companyId);
        Task<DynamicComponentSalaryRule?> GetByIdAsync(int id, int companyId);



            }
}
