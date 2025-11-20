using System.Collections.Generic;
using System.Threading.Tasks;
using HIT.DAL.Models;

namespace HIT.DAL.Interfaces
{
    public interface IDesignationRepository
    {
        Task<int> CreateAsync(Designation designation);
        Task<bool> UpdateAsync(int id, Designation designation);
        Task<bool> DeleteAsync(int id);
        Task<Designation?> GetByIdAsync(int id);

        // Add companyId parameter for filtering
        Task<List<Designation>> GetAllAsync(int companyId);

        // Bulk insert also needs companyId assigned in the objects
        Task<int[]> BulkInsertAsync(List<Designation> designations);

        Task<Designation?> GetByTitleAsync(string title, int companyId);
    }
}
