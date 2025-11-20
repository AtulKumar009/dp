using HIT.Common.DTOs.ApprovalMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ApprovalMaster
{
    public interface IRequestTypeMasterService
    {
        Task<RequestTypeMasterResponse> CreateRequestTypeAsync(RequestTypeMasterRequest request);
        Task<List<RequestTypeMasterResponse>> GetAllRequestTypesAsync();
    }
}
