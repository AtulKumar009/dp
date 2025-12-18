using HIT.Common.DTOs.SalaryCalculation;
using HIT.DAL.Models.SalaryCalculation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HIT.BLL.Services.SalaryCalculation.EmployeeSalaryService;

namespace HIT.BLL.Interfaces.SalaryCalculation
{
    public interface IEmployeeSalaryService
    {
        Task<EmployeeSalaryResponse?> CreateEmployeeSalaryAsync(EmployeeSalaryRequest employeeSalary);
        Task<bool> UpdateEmployeeSalaryAsync(EmployeeSalaryUpdateRequest employeeSalary);
        Task<EmployeeSalaryResponse?> GetEmployeeSalaryByIdAsync(int salaryId);
        Task<EmployeeSalaryResponse?> GetSalaryByEmployeeId(int employeeId);


        Task<List<EmployeeSalaryResponse>> GetAllEmployeeSalariesAsync();
        Task<int> BulkInsertOrUpdateAsync(IEnumerable<EmployeeSalaryRequest> salaries);
        Task<SalaryImportResult> ImportEmployeeSalariesFromExcelAsync(IFormFile file);
        Task<byte[]> ExportEmployeeSalariesToExcelAsync();
        Task<int> BulkInsertOrUpdateSystemAsync(IEnumerable<EmployeeSalarySystemRequest> salaries);
        Task<bool> UpdateSalaryByEmployeeIdAsync(EmployeeSalaryPartialUpdateRequest updateRequest);

    }
}
