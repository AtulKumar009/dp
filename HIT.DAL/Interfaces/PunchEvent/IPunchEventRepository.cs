using HIT.DAL.Models.PunchEvent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.PunchEvent
{
    public interface IPunchEventRepository
    {
        Task<int> CreatePunchEventAsync(PunchEventMaster model);
        Task<PunchEventMaster?> GetPunchEventByIdAsync(int companyId, int punchEventId);
        Task<IEnumerable<PunchEventMaster>> GetPunchEventsByEmployeeAndDateAsync(int companyId, int employeeId, DateTime punchDate);
        Task<IEnumerable<PunchEventMaster>> GetPunchEventsByCompanyAsync(int companyId);
    }
}
