using HIT.Common.DTOs.EmployeeTravelLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.EmployeeTravelLocation
{
    public interface IEmployeeTravelLocationService
    {
        Task<int> CreateEmployeeTravelLocationAsync(EmployeeTravelLocationRequest request);
        Task<List<EmployeeTravelLocationResponse>> GetEmployeeTravelLocationsByEmployeeIdAsync(int employeeId);
        Task<EmployeeTravelLocationResponse?> GetEmployeeTravelLocationByIdAsync(int id);
        Task<List<EmployeeTravelLocationResponse>> GetAlEmployeeTravelLocationAsync();
        Task<bool> UpdateEmployeeTravelLocationAsync(int id, UpdateTravelLocationRequest request);



    }
}
