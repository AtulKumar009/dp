using HIT.Common.DTOs.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ApprovalEngine
{
    public interface IGenericRequestService
    {

        Task<GenericRequestMasterResponse> CreateGenericRequestAsync(GenericRequestMasterRequest genericRequestMasterRequest);
        Task<List<GenericRequestMasterResponse>> GetAllGenericRequestsAsync();
        Task<List<GenericRequestWithDetailsResponse>> GetRequestsByEmployeeIdAsync(int employeeId);

        Task<GenericRequestMasterResponse?> GetGenericRequestByIdAsync(int genericRequestId);

    }
}
