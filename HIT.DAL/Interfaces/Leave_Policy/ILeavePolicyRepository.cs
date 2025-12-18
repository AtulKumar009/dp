using HIT.DAL.Models.Leave_Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Leave_Policy
{
    public interface ILeavePolicyRepository
    {
        Task<int> CreateAsync(LeavePolicyMaster entity);
        Task<LeavePolicyMaster?> GetByIdAsync(int leavePolicyId, int companyId);
        Task<IEnumerable<LeavePolicyMaster>> GetAllByCompanyAsync(int companyId);
        Task<bool> UpdateAsync(LeavePolicyMaster entity);
        Task<bool> UpdateStatusAsync(int leavePolicyId, bool isActive, int updatedBy);
    }
}
