using HIT.Common.DTOs.WorkLocation;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IWorkLocationService
    {
        Task<WorkLocationResponse?> CreateAsync(WorkLocationRequest request);
        Task<bool> UpdateAsync(int id, WorkLocationRequest request);
        Task<bool> DeleteAsync(int id);
        Task<WorkLocationResponse?> GetByIdAsync(int id, int companyId);
        Task<List<WorkLocationResponse>> GetAllAsync(int companyId);
        Task<byte[]> ExportToExcelAsync(int companyId);
        Task<WorkLocationImportResult> ImportFromExcelAsync(Stream fileStream, int companyId);
        int GetCurrentCompanyId(); // make this public for controller usage
    }
}
