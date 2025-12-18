using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Compliance
{
    public interface IComplianceRepository
    {
        Task<int> CreateComplianceAsync(ComplianceMaster model);
        Task<int> UpdateComplianceAsync(int id, ComplianceMaster model);
        Task<int> DeleteComplianceAsync(int complianceId, int updatedBy, int compnayId);
        Task<ComplianceMaster?> GetComplianceByIdAsync(int complianceId, int companyId);
        Task<IEnumerable<ComplianceMaster>> GetAllCompliancesAsync(int companyId);


    }
}
