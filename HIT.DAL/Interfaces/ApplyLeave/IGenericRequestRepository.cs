using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApplyLeave
{
    public interface IGenericRequestRepository
    {
        Task<int> CreateGeneraicMastersync(GenericRequestMaster model);
        Task<IEnumerable<GenericRequestMaster>> GetAllGenericRequestMastersAsync(int companyId);
        Task<IEnumerable<GenericRequestMaster>> GetAllGenericRequestsByCompanyAsync(int compnayId);
        Task<IEnumerable<GenericRequestMaster>> GetByReferenceIdsAsync(IEnumerable<int> referenceIds);
        Task<List<GenericRequestWithDetailsModel>> GetRequestsByEmployeeIdAsync(int employeeId, int companyId);
        Task<GenericRequestMaster> GetGenericRequestByIdAsync(int genericRequestId, int companyId);
        Task UpdateGenericRequestAsync(GenericRequestMaster model);
        Task<GenericRequestMaster?> GetByIdAsync(int genericRequestId);
        Task UpdateStatusAsync(int genericRequestId, int statusId);



    }
}
