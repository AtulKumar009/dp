using HIT.DAL.Models.SalaryCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.SalaryCalculation
{
    public interface ICalculatedSalaryRepository
    {
        Task<CalculatedSalary?> CreateCalculatedSalaryAsync(CalculatedSalary salary);
        Task<int> UpdateCalculatedSalaryAsync(CalculatedSalary salary);
        Task<CalculatedSalary?> GetCalculatedSalaryByIdAsync(int salaryId , int CompnayId);
        Task<List<CalculatedSalary>> GetAllCalculatedSalariesAsync(int CompnayId);
        Task<int> BulkInsertOrUpdateAsync(IEnumerable<CalculatedSalary> salaries);
        Task<CalculatedSalary?> GetByEmployeeMonthYearAsync(int employeeId, int month, int year, int companyId);
        Task<int> UpdateESICEmployeeAsync(int calculatedSalaryId, decimal newESICEmployee, int updatedBy);
        Task<List<CalculatedSalary>> GetCalculatedSalaryByEmployeeIdAsync(int employeeId, int companyId);
        Task<int> UpdatePFEmployeeAsync(int calculatedSalaryId, decimal pfEmployee, decimal totalDeductions, decimal netSalary, int updatedBy);
        Task<bool> ExistsByEmployeeAndDateAsync(int employeeId, DateTime date, int companyId);
        Task<int> UpdateOTSummaryAsync(
      int calculatedSalaryId,
      decimal overtimeHours,
      decimal overtimeAmount,
      decimal specialAllowance,
      decimal bonus,
      int updatedBy
  );


    }
}
