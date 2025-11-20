using HIT.Common.DTOs.OD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.OD
{
    public interface IOnDutyService
    {
        Task<OnDutyResponse?> GetOnDutyByIdAsync(int onDutyId);
       // Task<IEnumerable<OnDutyResponse>> GetOnDutyByIdsAsync();
        Task<OnDutyResponse> CreateonDutyAsync(OnDutyRequest onDutyRequest);
        Task<List<OnDutyResponse>> GetAllOnDutyAsync();

    }
}
