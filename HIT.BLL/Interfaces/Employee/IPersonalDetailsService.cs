using HIT.Common.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Employee
{
    public interface IPersonalDetailsService
    {
        Task<bool> SavePersonalDetailsAsync(EmployeePersonalDetailsRequest request);
      
        Task<bool> UpdatePersonalDetailsAsync(EmployeePersonalDetailsRequest request);
        Task<byte[]> ExportPersonalDetailsToExcelAsync();
        Task<bool> ImportPersonalDetailsFromExcelAsync(byte[] fileContent); // ✅ new
        Task<EmployeePersonalDetailsResponse?> GetPersonalDetailsAsync(int employeeId);

    }
}
