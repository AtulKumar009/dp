using HIT.DAL.Models.SalaryCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.SalaryCalculation
{
    public interface IEmployeeSalaryRepository
    {

        Task<EmployeeSalaryEntity?> CreateEmployeeSalaryAsync(EmployeeSalaryEntity employeeSalary);
        Task<int> UpdateEmployeeSalaryAsync(EmployeeSalaryEntity employeeSalary);
        Task<EmployeeSalaryEntity?> GetEmployeeSalaryByIdAsync(int salaryId, int companyId);
        Task<EmployeeSalaryEntity?> GetSalaryByEmployeeId(int employeeId, int companyId);
        Task<List<EmployeeSalaryEntity>> GetAllEmployeeSalariesAsync(int companyId);
        Task<int> BulkInsertOrUpdateAsync(IEnumerable<EmployeeSalaryEntity> salaries);
        Task<int> UpdateSalaryByEmployeeIdAsync(EmployeeSalaryEntity salary);



    }
}
