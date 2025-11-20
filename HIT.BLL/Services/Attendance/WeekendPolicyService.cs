using HIT.BLL.Interfaces.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Repositories.Attendance;
using HIT.DAL.Interfaces.Attendance;


namespace HIT.BLL.Services.Attendance
{
    public class WeekendPolicyService : IWeekendPolicyService
    {
        private readonly IWeekendPolicyMasterRepository _repository;

        public WeekendPolicyService(IWeekendPolicyMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> InsertOrUpdateWeekendPolicyAsync(WeekendPolicyMaster model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Weekend policy model cannot be null");

            return await _repository.CreateAsync(model);
        }

        public async Task<IEnumerable<WeekendPolicyMaster>> GetAllWeekendPoliciesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<WeekendPolicyMaster> GetWeekendPolicyByIdAsync(int weekendPolicyId)
        {
            if (weekendPolicyId <= 0)
                throw new ArgumentException("Invalid WeekendPolicyId", nameof(weekendPolicyId));

            return await _repository.GetByIdAsync(weekendPolicyId);
        }

        public async Task<bool> DeleteWeekendPolicyAsync(int weekendPolicyId)
        {
            if (weekendPolicyId <= 0)
                throw new ArgumentException("Invalid WeekendPolicyId", nameof(weekendPolicyId));

            return await _repository.DeleteAsync(weekendPolicyId);
        }
    }
}