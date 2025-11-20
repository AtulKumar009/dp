using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.PF
{
    public interface IPFEmployeeMappingRepository
    {
        Task<PFEmployeeMapping?> GetPFEmployeeMappingByIdAsync(int PFEmployeeMappingId, int companyId);
        Task<List<PFEmployeeMapping>> GetAllPFEmployeeMappingAsync(int companyId);
        Task<int> CreatePFEmployeeMappingAsync(PFEmployeeMapping createPf);
        Task<int> UpdatePFEmployeeMappingAsync(PFEmployeeMapping UpdatePf);
         Task<PFEmployeeMapping?> GetPFEmployeeMappingByEmployeeIdAsync(int employeeId, int companyId, DateTime payrollMonth);
    }
}
