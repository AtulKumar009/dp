using HIT.DAL.Models.EmployeeTravelLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.EmployeeTravelLocation
{
    public interface IEmployeeTravelLocationRepository
    {
        Task<int> InsertEmployeeTravelLocationAsync(EmployeeTravelLocationModel model);
        Task<IEnumerable<EmployeeTravelLocationModel>> GetTravelLocationsByEmployeeIdAsync(int employeeId, int companyId);
        Task<EmployeeTravelLocationModel?> GetTravelLocationByIdAsync(int id, int companyId);
        Task<IEnumerable<EmployeeTravelLocationModel>> GetAllTravelLocationsAsync(int companyId);
        Task<IEnumerable<EmployeeTravelLocationModel>> GetTravelLocationsByEmployeeAndDateAsync(int employeeId, DateTime startDate, DateTime endDate, int companyId);


        Task<bool> UpdateEmployeeTravelLocationAsync(int id, EmployeeTravelLocationModel model);

        // Optional for date range reporting:
    }
}
