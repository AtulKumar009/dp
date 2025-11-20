using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.DTOs.Salary;

namespace HIT.BLL.Interfaces.Salary
{
    public interface IOrgComponentConfigService
    {
        Task<IEnumerable<OrgComponentConfigDto>> GetAllComponentsAsync(int orgId );
        // Task<bool> UpdateComponentConfigAsync(List<OrgComponentConfigDto> components);
        Task<List<OrgComponentConfigDto>> UpdateComponentConfigAsync(List<OrgComponentConfigDto> components);

        Task<OrgComponentConfigDto> GetComponentByIdAsync(int id );
        Task<OrgComponentConfigDto> UpdateComponentByIdAsync(int id, OrgComponentConfigDto dto);
        Task<bool> DeleteComponentByIdAsync(int id);

    }
}
