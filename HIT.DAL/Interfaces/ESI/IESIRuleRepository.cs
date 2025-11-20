using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ESI
{
    public interface IESIRuleRepository
    {

        Task<ESIRuleMaster?> GetESIRuleById(int RuleId , int companyId);
        Task<List<ESIRuleMaster>> GetAllESIRules(int companyId);
        Task<int >CreateESIRuleAsync(ESIRuleMaster eSIRuleMaster);
        Task<int> UpdateESIRuleAsync(ESIRuleMaster eSIRuleMaster);



    }
}
