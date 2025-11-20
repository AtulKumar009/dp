using HIT.DAL.Models.Location;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Location
{
    public interface ILocationRepository
    {
        Task<LocationModel> CreateLocationAsync(LocationModel location);
        Task<LocationModel> UpdateLocationAsync(int LocationId  , LocationModel location);
        Task<List<LocationModel>> GetAllLocationsAsync(int compnayId);
        Task<List<LocationModel>> GetLocationsByIdAsync(int ? locationId , int companyId);
        Task<List<LocationModel>> GetLocationsByEmployeeIdAsync(int? employeeId, int companyId);

    }
}
