using HIT.BLL.Interfaces.Location;
using HIT.Common.DTOs.Location;
using HIT.DAL.Interfaces.Location;
using HIT.DAL.Models.Location;
using HIT.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace HIT.BLL.Services.Location
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<LocationService> _logger;

        public LocationService(
            ILocationRepository locationRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<LocationService> logger
            )
        {
            _locationRepository = locationRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private int GetCurrentCompanyId() =>
            _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
            ?? throw new UnauthorizedAccessException("Company context missing");

        private int GetCurrentUserId()
        {
            var idClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out int id))
            {
                throw new UnauthorizedAccessException("User context missing");
            }
            return id;
        }

        private string? GetCurrentUserName()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
        }

        // Input validation helper
        private void ValidateLocationRequest(LocationModelRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.Latitude < -90 || request.Latitude > 90)
                throw new ArgumentOutOfRangeException(nameof(request.Latitude), "Latitude must be between -90 and 90.");
            if (request.Longitude < -180 || request.Longitude > 180)
                throw new ArgumentOutOfRangeException(nameof(request.Longitude), "Longitude must be between -180 and 180.");
            // Add any more needed validations here
        }

        // ------------------ CREATE ------------------
        public async Task<LocationModelResponse> CreateLocationAsync(LocationModelRequest request, int? userIdFromRequest = null, string? userNameFromRequest = null)
        {
            try
            {
                ValidateLocationRequest(request);

                _logger.LogInformation("CreateLocationAsync called. userIdFromRequest={UserIdFromRequest}, userNameFromRequest={UserNameFromRequest}",
                    userIdFromRequest, userNameFromRequest);

                int resolvedUserId;
                string? resolvedUserName;

                if (userIdFromRequest.HasValue)
                {
                    resolvedUserId = userIdFromRequest.Value;
                    resolvedUserName = userNameFromRequest;
                    _logger.LogInformation("Using user info from request parameters: UserId={ResolvedUserId}, UserName={ResolvedUserName}",
                        resolvedUserId, resolvedUserName);
                }
                else
                {
                    resolvedUserId = GetCurrentUserId();
                    resolvedUserName = GetCurrentUserName();
                    _logger.LogInformation("Using user info from HttpContext: UserId={ResolvedUserId}, UserName={ResolvedUserName}",
                        resolvedUserId, resolvedUserName);
                }

                var companyId = GetCurrentCompanyId();
                _logger.LogInformation("Using CompanyId={CompanyId}", companyId);

                var model = new LocationModel
                {
                    UserId = resolvedUserId,
                    UserName = resolvedUserName,
                    CompanyId = companyId,
                    CreatedBy = GetCurrentUserId(),  // Creator is still current logged-in user
                    CreatedAt = DateTime.UtcNow,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    AccuracyMeters = request.AccuracyMeters,
                    Source = request.Source,
                    Address = request.Address,
                    City = request.City,
                    State = request.State,
                    Country = request.Country,
                    PostalCode = request.PostalCode,
                    LocationType = request.LocationType,
                    DeviceInfo = request.DeviceInfo,
                    IPAddress = request.IPAddress,
                    CapturedAt = request.CapturedAt ?? DateTime.UtcNow,
                };

                _logger.LogInformation("LocationModel to be created: {@LocationModel}", model);

                var created = await _locationRepository.CreateLocationAsync(model);
                _logger.LogInformation("Location created with LocationId={LocationId}", created.LocationId);

                return ToResponseDto(created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating location for user {UserId}", userIdFromRequest ?? GetCurrentUserId());
                throw;
            }
        }


        // ------------------ UPDATE ------------------
        public async Task<LocationModelResponse> UpdateLocationAsync(int locationId, LocationModelRequest request)
        {
            try
            {
                ValidateLocationRequest(request);

                var companyId = GetCurrentCompanyId();
                var existingList = await _locationRepository.GetLocationsByIdAsync(locationId, companyId);
                var existing = existingList.FirstOrDefault();

                if (existing == null)
                {
                    var msg = $"Location {locationId} not found for company {companyId}";
                    _logger.LogWarning(msg);
                    throw new KeyNotFoundException(msg);
                }

                existing.Latitude = request.Latitude;
                existing.Longitude = request.Longitude;
                existing.AccuracyMeters = request.AccuracyMeters;
                existing.Source = request.Source;
                existing.Address = request.Address;
                existing.City = request.City;
                existing.State = request.State;
                existing.Country = request.Country;
                existing.PostalCode = request.PostalCode;
                existing.LocationType = request.LocationType;
                existing.DeviceInfo = request.DeviceInfo;
                existing.IPAddress = request.IPAddress;
                existing.CapturedAt = request.CapturedAt ?? existing.CapturedAt;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = GetCurrentUserId();

                var updated = await _locationRepository.UpdateLocationAsync(locationId, existing);
                return ToResponseDto(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating location {LocationId} for user {UserId}", locationId, GetCurrentUserId());
                throw;
            }
        }

        // ------------------ GET ALL ------------------
        public async Task<List<LocationModelResponse>> GetAllLocationsAsync()
        {
            try
            {
                var companyId = GetCurrentCompanyId();
                var locations = await _locationRepository.GetAllLocationsAsync(companyId);
                return locations.Select(ToResponseDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all locations for company {CompanyId}", GetCurrentCompanyId());
                throw;
            }
        }

        // ------------------ GET BY LOCATION ID ------------------
        public async Task<List<LocationModelResponse>> GetLocationsByIdAsync(int? locationId)
        {
            try
            {
                var companyId = GetCurrentCompanyId();
                var locations = await _locationRepository.GetLocationsByIdAsync(locationId, companyId);
                return locations.Select(ToResponseDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting locations by id {LocationId} for company {CompanyId}", locationId, GetCurrentCompanyId());
                throw;
            }
        }

        // ------------------ GET BY EMPLOYEE ID ------------------
        public async Task<List<LocationModelResponse>> GetLocationsByEmployeeIdAsync(int? employeeId)
        {
            try
            {
                var companyId = GetCurrentCompanyId();
                var locations = await _locationRepository.GetLocationsByEmployeeIdAsync(employeeId, companyId);
                return locations.Select(ToResponseDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting locations for employee {EmployeeId} in company {CompanyId}", employeeId, GetCurrentCompanyId());
                throw;
            }
        }

        // ------------------ Mapping Helper ------------------
        private static LocationModelResponse ToResponseDto(LocationModel model)
        {
            return new LocationModelResponse
            {
                LocationId = model.LocationId,
                UserId = model.UserId,
                UserName = model.UserName,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                AccuracyMeters = model.AccuracyMeters,
                Source = model.Source,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Country = model.Country,
                PostalCode = model.PostalCode,
                LocationType = model.LocationType,
                DeviceInfo = model.DeviceInfo,
                IPAddress = model.IPAddress,
                CapturedAt = model.CapturedAt,
                CompanyId = model.CompanyId,
                CreatedAt = model.CreatedAt,
                CreatedBy = model.CreatedBy,
                UpdatedAt = model.UpdatedAt,
                UpdatedBy = model.UpdatedBy
            };
        }
    }
}
