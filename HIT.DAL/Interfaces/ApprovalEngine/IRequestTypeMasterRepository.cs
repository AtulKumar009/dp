using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApprovalEngine
{
    public interface IRequestTypeMasterRepository
    {
        Task<int> CreateRequestTypeAsync(RequestTypeMaster requestType);
        Task<IEnumerable<RequestTypeMaster>> GetAllRequestTypesAsync(int compnayId);
        Task<string?> GetRequestTypeNameByIdAsync(int requestTypeId);
        Task<int?> GetRequestTypeIdByCodeAsync(int requestTypeId);



    }
}
