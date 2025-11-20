using HIT.Common.DTOs.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ESI
{
    public interface IEmployeeESIDetailsService
    {
        Task<List<EmployeeESIDetailsResponse>> GetAllEmployeeESIDetails();
        Task<EmployeeESIDetailsResponse> CreateEmployeeESIDetails(EmployeeESIDetailsRequest request);
        Task<EmployeeESIDetailsResponse?> GetEmployeeESIDetailsByIdAsync(int employeeESIId);
        Task<EmployeeESIDetailsResponse?> GetEmployeeESIDetailsByEmployeeIdAsync(int employeeId);  // NEW
        Task<EmployeeESIDetailsResponse> UpdateEmployeeESIDetailsAsync(int employeeESIId, EmployeeESIDetailsRequest request);

    }
}
