using HIT.DAL.Models.EmployeeEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Attendance
{
    public interface IWeekendPolicyMappingRepository
    {
        Task<int> AddMappingAsync(WeekendPolicyMapping model);
        Task<bool> UpdateMappingAsync(int mappingId, WeekendPolicyMapping model);
        Task<bool> DeleteMappingAsync(int mappingId);
        Task<WeekendPolicyMapping> GetMappingByIdAsync(int mappingId);
        Task<IEnumerable<WeekendPolicyMapping>> GetAllMappingsAsync();
        Task<WeekendPolicyMaster> GetEffectivePolicyAsync(int employeeId, DateTime date);
        Task<IEnumerable<WeekendPolicyMapping>> GetMappingsAsync(int? employeeId, int? departmentId, int? locationId);
    }
}
