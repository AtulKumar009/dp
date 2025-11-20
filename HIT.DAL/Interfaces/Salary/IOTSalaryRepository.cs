using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Salary
{
    public interface IOTSalaryRepository
    {
        Task<SalaryEntity> CreateOrUpdateOTSalaryAsync(SalaryEntity salary);
        Task UpdateOTFieldsAsync(int salaryId, decimal otHours, decimal otRate, decimal otAmount, decimal specialAllowance);
        Task<SalaryEntity?> GetSalaryByIdAsync(int salaryId);
    }
}
