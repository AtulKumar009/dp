using HIT.Common.DTOs.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IDepartmentService
    {
        Task<int> CreateAsync(DepartmentRequest request);
        Task<bool> UpdateAsync(int id, DepartmentRequest request);
        Task<bool> DeleteAsync(int id);
        Task<DepartmentResponse?> GetByIdAsync(int id);
        Task<List<DepartmentResponse>> GetAllAsync();
        //  Task<int[]> CreateBulkAsync(List<DepartmentRequest> requests);
        Task<List<int>> CreateBulkAsync(List<DepartmentRequest> requests);
        Task BulkInsertAsync(List<DepartmentRequest> departments);
        Task<byte[]> ExportToExcelBytesAsync(List<DepartmentResponse> departments);



    }
}
