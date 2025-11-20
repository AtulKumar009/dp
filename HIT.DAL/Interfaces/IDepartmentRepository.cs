using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models;

namespace HIT.DAL.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<int> CreateAsync(Department dept, int companyId);
        Task<bool> UpdateAsync(int id, Department dept, int companyId);
        Task<bool> DeleteAsync(int id, int companyId);
        Task<Department?> GetByIdAsync(int id, int companyId);
        Task<List<Department>> GetAllAsync(int companyId);
        Task<int[]> BulkInsertAsync(List<Department> departments, int companyId);
        Task<Department?> GetByNameAsync(string name, int companyId);
        Task<bool> ExistsAsync(int id, int companyId);
        Task<int> GetCountAsync(int companyId);
       


    }
}
