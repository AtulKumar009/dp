using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.EmployeeTravelLocation;
using HIT.Common.DTOs.EmployeeTravelLocation;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.EmployeeTravelLocation;
using HIT.DAL.Models.EmployeeTravelLocation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.EmployeeTravelLocation
{
    public class EmployeeTravelLocationService : IEmployeeTravelLocationService
    {
        private readonly IEmployeeTravelLocationRepository _repo;
        private readonly IEmployeeService _employeeService;
        private readonly ITokenHelper _tokenHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<EmployeeTravelLocationService> _logger;

        public EmployeeTravelLocationService(
            IEmployeeTravelLocationRepository repo,
            IEmployeeService employeeService,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<EmployeeTravelLocationService> logger)
        {
            _repo = repo;
            _employeeService = employeeService;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found or invalid in token.");
            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        public async Task<int> CreateEmployeeTravelLocationAsync(EmployeeTravelLocationRequest request)
        {
            try
            {
                int userId = GetCurrentUserId();
                int companyId = GetCurrentCompanyId();

                var model = new EmployeeTravelLocationModel
                {
                    EmployeeId = userId,
                    StartLatitude = request.StartLatitude,
                    StartLongitude = request.StartLongitude,
                    StartAddress = request.StartAddress,
                    StartDate = request.StartDate,
                    EndLatitude = request.EndLatitude,
                    EndLongitude = request.EndLongitude,
                    EndAddress = request.EndAddress,
                    EndDate = request.EndDate,
                    Purpose = request.Purpose,
                    DeviceInfo = request.DeviceInfo,
                    IPAddress = request.IPAddress,
                    CompanyId = companyId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                int id = await _repo.InsertEmployeeTravelLocationAsync(model);
                _logger.LogInformation("Travel location created successfully for EmployeeId {EmployeeId} with Id {Id}.", userId, id);
                return id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating travel location for EmployeeId.");
                throw;
            }
        }
        public async Task<bool> UpdateEmployeeTravelLocationAsync(int id, UpdateTravelLocationRequest request)
        {
            try
            {
                int userId = GetCurrentUserId();
                int companyId = GetCurrentCompanyId();

                var existing = await _repo.GetTravelLocationByIdAsync(id, companyId);
                if (existing == null)
                {
                    _logger.LogWarning("Travel location with Id {Id} not found.", id);
                    return false;
                }

                // Only update end fields
                existing.EndLatitude = request.EndLatitude;
                existing.EndLongitude = request.EndLongitude;
                existing.EndAddress = request.EndAddress;
                existing.EndDate = request.EndDate;
                existing.Purpose = request.Purpose;
                existing.DeviceInfo = request.DeviceInfo;
                existing.IPAddress = request.IPAddress;

                bool updated = await _repo.UpdateEmployeeTravelLocationAsync(id, existing);
                _logger.LogInformation("Updated travel location with Id {Id} for EmployeeId {EmployeeId}.", id, existing.EmployeeId);
                return updated;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating travel location by Id {Id}.", id);
                throw;
            }
        }

        public async Task<List<EmployeeTravelLocationResponse>> GetEmployeeTravelLocationsByEmployeeIdAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var trips = await _repo.GetTravelLocationsByEmployeeIdAsync(employeeId, companyId);
                var employee = await _employeeService.GetByIdAsync(employeeId);

                string employeeName = employee?.FullName ?? "";

                var result = trips.Select(t => new EmployeeTravelLocationResponse
                {
                    Id = t.Id,
                    EmployeeId = t.EmployeeId,
                    EmployeeName = employeeName,
                    StartLatitude = t.StartLatitude,
                    StartLongitude = t.StartLongitude,
                    StartAddress = t.StartAddress,
                    StartDate = t.StartDate,
                    EndLatitude = t.EndLatitude,
                    EndLongitude = t.EndLongitude,
                    EndAddress = t.EndAddress,
                    EndDate = t.EndDate,
                    Purpose = t.Purpose,
                    DeviceInfo = t.DeviceInfo,
                    IPAddress = t.IPAddress,
                    CompanyId = t.CompanyId,
                    CreatedAt = t.CreatedAt
                }).ToList();
                _logger.LogInformation("Fetched {Count} travel locations for EmployeeId {EmployeeId}.", result.Count, employeeId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting travel locations for EmployeeId {EmployeeId}.", employeeId);
                throw;
            }
        }
       
        public async Task<EmployeeTravelLocationResponse?> GetEmployeeTravelLocationByIdAsync(int id)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var t = await _repo.GetTravelLocationByIdAsync(id, companyId);
                if (t == null)
                {
                    _logger.LogWarning("Travel location with Id {Id} not found.", id);
                    return null;
                }

                var employee = await _employeeService.GetByIdAsync(t.EmployeeId);
                string employeeName = employee?.FullName ?? "";

                var response = new EmployeeTravelLocationResponse
                {
                    Id = t.Id,
                    EmployeeId = t.EmployeeId,
                    EmployeeName = employeeName,
                    StartLatitude = t.StartLatitude,
                    StartLongitude = t.StartLongitude,
                    StartAddress = t.StartAddress,
                    StartDate = t.StartDate,
                    EndLatitude = t.EndLatitude,
                    EndLongitude = t.EndLongitude,
                    EndAddress = t.EndAddress,
                    EndDate = t.EndDate,
                    Purpose = t.Purpose,
                    DeviceInfo = t.DeviceInfo,
                    IPAddress = t.IPAddress,
                    CompanyId = t.CompanyId,
                    CreatedAt = t.CreatedAt
                };
                _logger.LogInformation("Fetched travel location for Id {Id} (EmployeeId {EmployeeId}).", id, t.EmployeeId);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting travel location by Id {Id}.", id);
                throw;
            }
        }

        public async Task<List<EmployeeTravelLocationResponse>> GetAlEmployeeTravelLocationAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var allTrips = await _repo.GetAllTravelLocationsAsync(companyId);
                if (allTrips == null || !allTrips.Any())
                {
                    _logger.LogWarning("No travel locations found for companyId {CompanyId}.", companyId);
                    return new List<EmployeeTravelLocationResponse>();
                }

                var employeeIds = allTrips.Select(t => t.EmployeeId).Distinct().ToList();

                // Efficient in-memory join using your available GetAllAsync() method
                var allEmployees = await _employeeService.GetAllAsync();
                var employeeDict = allEmployees
                    .Where(e => employeeIds.Contains(e.Id))
                    .ToDictionary(e => e.Id, e => e.FullName ?? "");

                var responses = allTrips.Select(t => new EmployeeTravelLocationResponse
                {
                    Id = t.Id,
                    EmployeeId = t.EmployeeId,
                    EmployeeName = employeeDict.TryGetValue(t.EmployeeId, out var name) ? name : "",
                    StartLatitude = t.StartLatitude,
                    StartLongitude = t.StartLongitude,
                    StartAddress = t.StartAddress,
                    StartDate = t.StartDate,
                    EndLatitude = t.EndLatitude,
                    EndLongitude = t.EndLongitude,
                    EndAddress = t.EndAddress,
                    EndDate = t.EndDate,
                    Purpose = t.Purpose,
                    DeviceInfo = t.DeviceInfo,
                    IPAddress = t.IPAddress,
                    CompanyId = t.CompanyId,
                    CreatedAt = t.CreatedAt
                }).ToList();

                _logger.LogInformation("Fetched {Count} travel locations for CompanyId {CompanyId}.", responses.Count, companyId);
                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all employee travel locations for company.");
                throw;
            }
        }

    }
}
