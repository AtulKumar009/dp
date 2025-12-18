using HIT.DAL.Models;
using HIT.DAL.Models.Salary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Salary
{
    public interface ISalaryRepository
    {
        Task<SalaryEntity> InsertOrUpdateSalaryAsync(SalaryEntity request);
        Task<SalaryEntity> InsertSalaryAsync(SalaryEntity request);
        // Task BulkInsertOrUpdateSalariesAsync(IEnumerable<SalaryEntity> salaries);
        Task BulkInsertOrUpdateSalariesByCodeAsync(IEnumerable<SalaryEntity> salaries);
     //   Task<SalaryEntity> InsertOrUpdateSalaryAsync(SalaryEntity salary);
        Task<SalaryEntity> GetSalaryByIdAsync(int salaryId, int companyId);
        Task<IEnumerable<SalaryEntity>> GetSalaryByEmployeeAsync(int employeeId, int year, int month);
        Task<IEnumerable<(int Month, int Year)>> GetSalaryPeriodsByEmployeeAsync(int employeeId);
        Task<IEnumerable<SalaryEntity>> GetAllSalariesByCompanyAsync(int companyId);
        Task<SalaryEntity?> GetSalaryForEmployeeAsync(int employeeId, int year, int month);
        Task UpdatePFAsync(int employeeId, int year, int month, decimal pfAmount);
        Task UpdateOTFieldsAsync(
      int salaryId,
      decimal otHours,
      decimal otRate,
      decimal otAmount,
      decimal specialAllowance,
      decimal adjustedOTHours,
      decimal adjustedOTAmount,
      decimal overflowHours,
      decimal overflowAmount,
      decimal bonus
  );
        Task UpdateEmployeeESIAsync(int employeeId, int year, int month, decimal esiAmount);
        Task<List<SalaryEntity>> GetAllSalaryByMonthAsync(int companyId, int month);
        Task<List<SalaryEntity>> GetAllSalaryByYearAsync(int companyId, int year);

        Task<List<SalaryEntity>>GetSalaryByEmployeeIdAsync(int employeeId, int year  , int month , int companyId);
        Task<List<SalaryEntity>> GetSalariesWithStatusAsync(int companyId, int year, int month);
        Task UpdateOTByEmployeeCodeAsync(string employeeCode, int month, int year, decimal otHours, decimal otRate, decimal otAmount, decimal specialAllowance = 0);


        //Task<decimal> GetBasicSalaryForEmployeeAsync(int employeeId, int year, int month);

        Task<SalaryEntity?> GetSalaryEmployeeIdAsync(int employeeId, int year, int month);



    }
}
