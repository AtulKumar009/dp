using HIT.DAL.Models.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.StatusMaster
{
    public interface IStatusMasterRespository
    {
        Task<int>CreateStatusAsync(StatusMasterModel status);
        Task<IEnumerable<StatusMasterModel>> GetAllStatusesAsync(int companyId);

    }
}
