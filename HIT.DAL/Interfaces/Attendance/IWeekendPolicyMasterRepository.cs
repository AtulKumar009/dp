using HIT.DAL.Models.EmployeeEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Attendance
{
    public interface IWeekendPolicyMasterRepository
    {
        Task<int> CreateAsync(WeekendPolicyMaster policy);
        Task<bool> UpdateAsync(WeekendPolicyMaster policy);
        Task<bool> DeleteAsync(int policyId);
        Task<List<WeekendPolicyMaster>> GetAllAsync();
        Task<WeekendPolicyMaster?> GetByIdAsync(int policyId);
    }
}
