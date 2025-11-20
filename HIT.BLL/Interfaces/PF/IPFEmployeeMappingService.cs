using HIT.Common.DTOs.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.PF
{
    public interface IPFEmployeeMappingService
    {
        Task<createPFEmployeeMappingResponse> CreatePFEmployeeMappingAsync(createPFEmployeeMappingRequest request);
         Task<updatePFEmployeeMappingResponse> UpdatePFEmployeeMappingAsync(int id , updatePFEmployeeMappingRequest request);
        Task<PFEmployeeMappingResponse?> GetPFEmployeeMappingByIdAsync(int PFSettingsId);

        Task<List<PFEmployeeMappingResponse>> GetAllPFEmployeeMappingAsync();
    }
}
