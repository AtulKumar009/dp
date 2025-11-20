using HIT.BLL.Interfaces.Attendance;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using HIT.DAL.Models.EmployeeEntity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Attendance
{
    public class WeekendPolicyMappingService : IWeekendPolicyMappingService
    {
        private readonly IWeekendPolicyMappingRepository _repository;

        public WeekendPolicyMappingService(IWeekendPolicyMappingRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> InsertWeekendPolicyMapping(WeekendPolicyMapping mapping)
        {
            return await _repository.AddMappingAsync(mapping);
        }

        public async Task<bool> UpdateWeekendPolicyMapping(WeekendPolicyMapping mapping)
        {
            // Assuming `MappingId` is required in the object
            if (mapping == null || mapping.MappingId <= 0)
                throw new ArgumentException("Invalid Mapping ID for update.");

            return await _repository.UpdateMappingAsync(mapping.MappingId, mapping);
        }

        public async Task<bool> DeleteWeekendPolicyMapping(int mappingId)
        {
            return await _repository.DeleteMappingAsync(mappingId);
        }

        public async Task<IEnumerable<WeekendPolicyMapping>> GetWeekendPolicyMappings(int? employeeId, int? departmentId, int? locationId)
        {
            return await _repository.GetMappingsAsync(employeeId, departmentId, locationId);
        }

        public async Task<WeekendPolicyMapping> GetMappingByIdAsync(int mappingId)
        {
            return await _repository.GetMappingByIdAsync(mappingId);
        }

        public async Task<IEnumerable<WeekendPolicyMapping>> GetAllMappingsAsync()
        {
            return await _repository.GetAllMappingsAsync();
        }

        public async Task<WeekendPolicyMaster> GetEffectivePolicyAsync(int employeeId, DateTime date)
        {
            return await _repository.GetEffectivePolicyAsync(employeeId, date);
        }
    }
}
