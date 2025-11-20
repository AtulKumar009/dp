using HIT.DAL.Models.Attendance;
using HIT.DAL.Models.EmployeeEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Attendance
{
    public interface IWeekendPolicyMappingService
    {
        Task<int> InsertWeekendPolicyMapping(WeekendPolicyMapping mapping);
        Task<bool> UpdateWeekendPolicyMapping(WeekendPolicyMapping mapping);
        Task<bool> DeleteWeekendPolicyMapping(int mappingId);
        Task<IEnumerable<WeekendPolicyMapping>> GetWeekendPolicyMappings(int? employeeId, int? departmentId, int? locationId);
        Task<WeekendPolicyMapping> GetMappingByIdAsync(int mappingId);
        Task<WeekendPolicyMaster> GetEffectivePolicyAsync(int employeeId, DateTime date);
    }
}


