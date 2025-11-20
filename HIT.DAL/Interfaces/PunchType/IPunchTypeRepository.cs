
using HIT.DAL.Models.PunchTypeMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.PunchType
{
    public interface IPunchTypeRepository
    {
        Task<int> CreatePunchTypeAsync(PunchTypeMaster punchType);
        Task<List<PunchTypeMaster>> GetAllPunchTypesAsync(int companyId);
        Task<PunchTypeMaster?> GetPunchTypeByIdAsync(int punchTypeId, int companyId);
    }
}
