using HIT.DAL.Models.SalaryStruct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.SalaryStruct
{
    public interface IAttendanceSalaryRuleRepository
    {
        Task<int> CreateAsync(AttendanceSalaryRule rule);

        Task<bool> UpdateAsync(AttendanceSalaryRule rule);
        Task<AttendanceSalaryRule?> GetByIdAsync(int id, int companyId);
        Task<List<AttendanceSalaryRule>> GetAllAsync(int companyId);
    }
}
