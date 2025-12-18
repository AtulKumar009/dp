using HIT.Common.DTOs.Salary;
using HIT.Common.DTOs.SalaryCalculation;
using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HIT.BLL.Interfaces.Salary
{
    public interface ISalaryService
    {
        Task<SalaryDetailsResponseDto> CreateOrUpdateSalaryAsync(SalaryDetailsRequestDto request);
        //  Task<SalaryDetailsResponseDto> GetSalaryByIdAsync(int salaryId);
        Task<IEnumerable<SalaryDetailsResponseDto>> GetSalaryByEmployeeAsync(int employeeId, int year, int month);
        Task<SalaryDetailsResponseDto> CreateSalaryAsync(SalaryDetailsRequestDto request);
        Task<SalaryDetailsResponseDto> UpdateSalaryAsync(SalaryDetailsRequestDto request);
        Task<IEnumerable<MonthYearDto>> GetSalaryPeriodsAsync(int employeeId);
        Task<byte[]> ExportSalaryAsync(int employeeId, int year, int month);
        Task ImportSalaryAsync(Stream excelStream);
        Task<SalaryDetailsResponseDto> GetSalaryByIdAsync(int salaryId);
        Task<byte[]> ExportAllSalariesAsync();
        Task<IEnumerable<SalaryListResponseDto>> GetAllSalariesByYearAsync(int year);
        Task<IEnumerable<SalaryListResponseDto>> GetAllSalariesByMonthAsync(int month);
        Task<IEnumerable<SalaryListResponseDto>> GetSalariesByEmployeeIdAsync(int employeeId, int month, int year);
       
        Task BulkInsertOrUpdateSalariesByCodeAsync(IEnumerable<SalaryEntity> salaries);
        Task<decimal> GetBasicSalaryForEmployeeAsync(int employeeId, int year, int month);
      //  Task<SalaryDetailsResponseDto> ProcessSalaryForEmployeeAsync(int employeeId, int month, int year);

       




    }
}

