using HIT.DAL.Models.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Work_Type
{
    public interface IEmployeeWorkTypeRepository
    {
        Task<EmployeeWorkType> GetByIdAsync(int id , int compnayId);
        Task<List<EmployeeWorkType>> BulkCreateAsync(List<EmployeeWorkType> list);
        Task<EmployeeWorkType?> UpdateAsync(EmployeeWorkType model);
        Task<EmployeeWorkType> CreateAsync(EmployeeWorkType model);
        Task<bool> DeleteAsync(int id);
        Task<List<EmployeeWorkType>> GetByEmployeeIdAsync(int employeeId, int companyId);
        Task<EmployeeWorkType?> GetByEmployeeAndWorkTypeAsync(int employeeId, int workTypeId, int companyId);
        Task<List<EmployeeWorkType>> GetAllAsync(int companyId);
    }
}
