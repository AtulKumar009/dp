using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Compliance
{
    public interface IOTRateSlabAssignmentRuleRepository
    {
        Task<IEnumerable<OTRateSlabAssignmentRule>> GetAllAsync();
        Task<OTRateSlabAssignmentRule?> GetByIdAsync(int id);
        Task<int> CreateAsync(OTRateSlabAssignmentRule model);
        Task<bool> UpdateAsync(OTRateSlabAssignmentRule model);
        Task<bool> DeleteAsync(int id);
    }

}
