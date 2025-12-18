using HIT.Common.DTOs.Department;
using HIT.Common.DTOs.Employee;
using HIT.Common.DTOs.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IEmployeeService
    {
        Task<int> CreateAsync(EmployeeRequest request);
        Task<EmployeeResponse?> GetByIdAsync(int id);
        Task<List<EmployeeResponse>> GetAllAsync();
        Task<bool> UpdateAsync(int id, EmployeeRequest request);
        Task<bool> DeleteAsync(int id);
        Task<EmployeeImportSummary> ImportAsync(List<EmployeeImportRequest> requests);
        Task<byte[]> ExportEmployeesAsync();
        Task<EmployeeImportSummary> ImportEmployeesAsync(Stream fileStream);

        Task<EmployeeComplianceImportSummary> ImportComplianceAsync(Stream fileStream);
        Task<byte[]> ExportComplianceTemplateAsync();
        Task<string> UpdateProfileImageAsync(int employeeId,Stream imageStream, string fileName, string contentType);



    }
}
