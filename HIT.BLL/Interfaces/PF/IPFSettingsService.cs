using HIT.Common.DTOs.EmployeeLeave;
using HIT.Common.DTOs.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.PF
{
    public interface IPFSettingsService
    {

        Task<CreatePFSettingsResponse> CreatePFSettingsAsync(createPFSettingsRequest request);
        Task<UpdatePFSettingsResponse> UpdatePFSettingsAsync(int id, UpdatePFSettingsRequest request);
        Task<CreatePFSettingsResponse?> GetPFSettingsByIdAsync(int PFSettingsId);

         Task<List<CreatePFSettingsResponse>> GetAllPFSettingsAsync();
    }
}
