using HIT.Common.DTOs.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Compliance
{
    public interface IOTRateSlabAssignmentRuleService
    {
        Task<OTRateSlabAssignmentRuleResponseDto> CreateAsync(OTRateSlabAssignmentRuleRequestDto dto);
        Task<bool> UpdateAsync(int id, OTRateSlabAssignmentRuleRequestDto dto);
        Task<bool> DeleteAsync(int id);
        Task<OTRateSlabAssignmentRuleResponseDto?> GetByIdAsync(int id);
        Task<IEnumerable<OTRateSlabAssignmentRuleResponseDto>> GetAllAsync();
    }
}
