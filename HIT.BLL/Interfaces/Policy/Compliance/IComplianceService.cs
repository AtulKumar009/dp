using HIT.Common.DTOs.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Compliance
{
    public interface IComplianceService
    {
        Task<ComplianceResponseDTO> CreateComplianceAsync(ComplianceRequestDTO request);
        Task<ComplianceResponseDTO> UpdateComplianceAsync(int id, ComplianceRequestDTO request);
        Task<int> DeleteComplianceAsync(int id, string updatedBy);
        Task<ComplianceResponseDTO?> GetComplianceByIdAsync(int complianceId);
        Task<IEnumerable<ComplianceResponseDTO>> GetAllCompliancesAsync();




    }
}
