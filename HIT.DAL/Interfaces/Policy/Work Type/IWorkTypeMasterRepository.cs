using HIT.DAL.Models.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Work_Type
{
    public interface IWorkTypeMasterRepository
    {

         Task<int> AddWorkTypeMasterAsync(WorkTypeMaster workType);
        Task<IEnumerable<WorkTypeMaster>> GetAllWorkTypesAsync(int companyId);
        Task<WorkTypeMaster?> GetWorkTypeByIdAsync(int id, int companyId);
        Task<bool> UpdateWorkTypeAsync(WorkTypeMaster workType);
    }
}
