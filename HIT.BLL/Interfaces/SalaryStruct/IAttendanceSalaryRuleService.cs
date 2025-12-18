using HIT.Common.DTOs.SalaryCalculation;
using HIT.Common.DTOs.SalaryStruct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.SalaryStruct
{
    public interface IAttendanceSalaryRuleService
    {

        Task<AttendanceSalaryRuleResponse> CreateAttendanceSalaryRuleAsync(AttendanceSalaryRuleRequest request);

        Task<bool> UpdateAttendanceSalaryRuleAsync(AttendanceSalaryRuleRequest request, int Id);
        Task<AttendanceSalaryRuleResponse?> GetAttendanceSalaryRuleByIdAsync(int id);
        Task<List<AttendanceSalaryRuleResponse>> GetAllAttendanceSalaryRuleAsync();




    }
}
