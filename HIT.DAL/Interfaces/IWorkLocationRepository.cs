using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models;
namespace HIT.DAL.Interfaces
{
    public interface IWorkLocationRepository
    {
        Task<int> CreateAsync(WorkLocation location);
        Task<bool> UpdateAsync(int id, WorkLocation location);
        Task<bool> DeleteAsync(int id);
        Task<WorkLocation?> GetByIdAsync(int id);
        Task<List<WorkLocation>> GetAllAsync(int companyId); // filter by company
        Task<WorkLocation?> GetDuplicateAsync(WorkLocation location); // includes company
        Task<WorkLocation?> GetByNameAsync(string name, int companyId); // include company filter
    }
}
