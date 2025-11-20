using HIT.Common.DTOs.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Work_Type
{
    public interface IWorkTypeMasterService
    {
        Task<WorkTypeMasterResponse> CreateWorkTypeAsync(WorkTypeMasterRequest workType);
        Task<IEnumerable<WorkTypeMasterResponse>> GetAllWorkTypesAsync();
        Task<WorkTypeMasterResponse?> GetWorkTypeByIdAsync(int id);
        Task<bool> UpdateWorkTypeAsync(int id, WorkTypeMasterRequest workType);

    }
}
