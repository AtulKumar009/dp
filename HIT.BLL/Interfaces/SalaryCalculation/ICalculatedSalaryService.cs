using HIT.Common.DTOs.Salary;
using HIT.Common.DTOs.SalaryCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HIT.BLL.Services.SalaryCalculation.CalculatedSalaryService;

namespace HIT.BLL.Services.SalaryCalculation
{
    public interface ICalculatedSalaryService
    {
        Task<CalculatedSalaryResponse>GenereateSalaryEmployee(CalculatedSalaryRequest request);
        Task<List<CalculatedSalaryResponse>> GetAllCalculatedSalariesAsync();
        Task<CalculatedSalaryResponse?> GetCalculatedSalaryByIdAsync(int calculatedSalaryId);
        Task<List<CalculatedSalaryResponse>> GenerateOrUpdateSalaryForAllEmployees(int month, int year);
        Task<bool> UpdateEmployeeESIC(int calculatedSalaryId, decimal esicAmount);
        Task<List<CalculatedSalaryResponse>> GetCalculatedSalaryByEmployeeIdAsync(int employeeId);
        Task<bool> UpdateEmployeePF(int calculatedSalaryId, decimal pfAmount);

        Task<List<CalculatedSalaryStatusResponse>> CalculateSalaryFromAttendanceAsync(int month, int year);






    }
}
