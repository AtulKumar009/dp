using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.EmployeeEntity;
namespace HIT.BLL.Interfaces.Attendance
{
    public interface IWeekendPolicyService
    {
        Task<int> InsertOrUpdateWeekendPolicyAsync(WeekendPolicyMaster model);
        Task<IEnumerable<WeekendPolicyMaster>> GetAllWeekendPoliciesAsync();
        Task<WeekendPolicyMaster> GetWeekendPolicyByIdAsync(int weekendPolicyId);
        Task<bool> DeleteWeekendPolicyAsync(int weekendPolicyId);
    }
}
