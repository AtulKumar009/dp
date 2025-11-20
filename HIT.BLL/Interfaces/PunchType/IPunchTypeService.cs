using HIT.Common.DTOs.PunchType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.PunchType
{
    public interface IPunchTypeService
    {
        Task<List<PunchTypeMasterResponse>> GetAllPunchTypes();
        Task<List<PunchTypeMasterResponse?>> GetPunchTypesById(int punchId);
        Task<PunchTypeMasterResponse> CreatePunchType(PunchTypeMasterRequest request);
    }
}
