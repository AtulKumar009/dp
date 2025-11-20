using HIT.Common.DTOs.OT;
using HIT.Common.DTOs.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HIT.BLL.Interfaces.Policy.Compliance
{
    public interface IOTRateSlabMasterService
    {
        Task<OTRateSlabMasterResponse> CreateOTRateSlabAsync(OTRateSlabMasterRequest dto);
        Task<OTRateSlabMasterResponse> UpdateOTRateSlabAsync(int id, OTRateSlabMasterRequest dto);
        Task<IEnumerable<OTRateSlabMasterResponse>> GetAllOTRateSlabsAsync();
        Task<OTRateSlabMasterResponse?> GetOTRateSlabByIdAsync(int id);
        Task<OTRateSlabLimitDto?> GetOTLimitsForEmployeeAsync(int employeeId, DateTime attendanceDate);


    }
}
