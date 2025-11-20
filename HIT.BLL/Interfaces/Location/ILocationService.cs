using HIT.Common.DTOs.Location;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Location
{
    public interface ILocationService
    {
        // CREATE
        Task<LocationModelResponse> CreateLocationAsync(LocationModelRequest request, int? userIdFromRequest = null, string? userNameFromRequest = null);
        // UPDATE
        Task<LocationModelResponse> UpdateLocationAsync(int locationId, LocationModelRequest request);

        // GET ALL for a company
        Task<List<LocationModelResponse>> GetAllLocationsAsync();

        // GET BY LOCATION ID
        Task<List<LocationModelResponse>> GetLocationsByIdAsync(int? locationId);

        // GET BY EMPLOYEE ID (UserId)
        Task<List<LocationModelResponse>> GetLocationsByEmployeeIdAsync(int? employeeId);
    }
}
