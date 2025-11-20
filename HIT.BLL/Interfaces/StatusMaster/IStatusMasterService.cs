using HIT.Common.DTOs.StatusMaster;
using HIT.DAL.Models.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.StatusMaster
{
    public interface IStatusMasterService
    {
        Task<StatusMasterResponse>CreateStatusAsync(StatusMasterRequest request);
        Task<List<StatusMasterResponse>> GetAllStatusByAsync();
    }
}
