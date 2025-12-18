using HIT.DAL.Models.SalaryCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.SalaryCalculation
{
    public interface ISalaryCalculationTypeConfigRepository
    {
        Task<int> CreateAsync(SalaryCalculationTypeConfig model);
        Task<bool> UpdateAsync(SalaryCalculationTypeConfig model);
        Task<bool> DeleteAsync(int id);
        Task<SalaryCalculationTypeConfig?> GetByIdAsync(int id);
        Task<List<SalaryCalculationTypeConfig>> GetByCompanyIdAsync(int companyId);
        Task<List<SalaryCalculationTypeConfig>> GetAllAsync();
        Task<SalaryCalculationTypeConfig?> GetByCompanyIdAndTypeAsync(int companyId, int calculationType);
    }
}
