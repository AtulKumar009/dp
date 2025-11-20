using HIT.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IPayScheduleRepository
    {
        Task<int> CreateAsync(PaySchedule paySchedule);
        Task<PaySchedule?> GetByIdAsync(int id);
        Task<List<PaySchedule>> GetAllAsync(int companyId); // tenant-aware
        Task<bool> UpdateAsync(PaySchedule paySchedule);
        Task<bool> DeleteAsync(int id, int companyId); // tenant-aware
        //Task<PaySchedule?> GetByNameAsync(string name, int companyId);
        Task<PaySchedule?> GetByNameAsync(string name, int companyId);
        Task<PaySchedule?> GetByCompanyIdAsync(int companyId);
    }
}
