using HIT.Common.DTOs.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HIT.BLL.Services.Policy.Work_Type.EmployeeWorkTypeService;

namespace HIT.BLL.Interfaces.Policy.Work_Type
{
    public interface IEmployeeWorkTypeService
    {
        // CRUD
        Task<EmployeeWorkTypeResponse> CreateAsync(EmployeeWorkTypeRequest request);
        Task<EmployeeWorkTypeResponse> UpdateAsync(EmployeeWorkTypeUpdateRequest request);
        Task<bool> DeleteAsync(int id);
        Task<EmployeeWorkTypeResponse> GetByIdAsync(int id);
        Task<List<EmployeeWorkTypeResponse>> GetAllAsync();

        // Import + Export
        Task<string> ImportEmployeeWorkTypesAsync(Stream fileStream);
        Task<ExportResult> ExportEmployeeWorkTypesAsync();
    }
}
