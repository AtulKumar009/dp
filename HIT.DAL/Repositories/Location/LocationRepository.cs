using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Location;
using HIT.DAL.Models.Location;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Location
{
    public class LocationRepository : BaseRepository , ILocationRepository
    {
        private readonly ILogger<LocationRepository> _logger;

        public LocationRepository(ILogger<LocationRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            try
            {
                return await operation(connection);
            }
            finally
            {
                // auto-dispose, handled by 'using'
            }
        }

        // ===== CREATE =====
        public async Task<LocationModel> CreateLocationAsync(LocationModel location)
        {
            if (location == null) throw new ArgumentNullException(nameof(location));
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", location.UserId);
                    parameters.Add("@UserName", location.UserName);
                    parameters.Add("@Latitude", location.Latitude);
                    parameters.Add("@Longitude", location.Longitude);
                    parameters.Add("@AccuracyMeters", location.AccuracyMeters);
                    parameters.Add("@Source", location.Source);
                    parameters.Add("@Address", location.Address);
                    parameters.Add("@City", location.City);
                    parameters.Add("@State", location.State);
                    parameters.Add("@Country", location.Country);
                    parameters.Add("@PostalCode", location.PostalCode);
                    parameters.Add("@LocationType", location.LocationType);
                    parameters.Add("@DeviceInfo", location.DeviceInfo);
                    parameters.Add("@IPAddress", location.IPAddress);
                    parameters.Add("@CapturedAt", location.CapturedAt);
                    parameters.Add("@CompanyId", location.CompanyId);
                    parameters.Add("@CreatedAt", location.CreatedAt);
                    parameters.Add("@CreatedBy", location.CreatedBy);

                    const string sql = @"
                        INSERT INTO Locations
                        (UserId, UserName, Latitude, Longitude, AccuracyMeters, Source,
                         Address, City, State, Country, PostalCode, LocationType, DeviceInfo,
                         IPAddress, CapturedAt, CompanyId, CreatedAt, CreatedBy)
                        VALUES
                        (@UserId, @UserName, @Latitude, @Longitude, @AccuracyMeters, @Source,
                         @Address, @City, @State, @Country, @PostalCode, @LocationType, @DeviceInfo,
                         @IPAddress, @CapturedAt, @CompanyId, @CreatedAt, @CreatedBy);
                        SELECT CAST(SCOPE_IDENTITY() as int);";

                    var newId = await conn.QuerySingleAsync<int>(sql, parameters);

                    location.LocationId = newId;
                    return location;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create location for user {UserId}.", location.UserId);
                throw;
            }
        }

        // ===== UPDATE =====
        public async Task<LocationModel> UpdateLocationAsync(int locationId, LocationModel location)
        {
            if (location == null) throw new ArgumentNullException(nameof(location));
            if (locationId <= 0) throw new ArgumentException("LocationId must be valid.", nameof(locationId));
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@LocationId", locationId);
                    parameters.Add("@UserId", location.UserId);
                    parameters.Add("@UserName", location.UserName);
                    parameters.Add("@Latitude", location.Latitude);
                    parameters.Add("@Longitude", location.Longitude);
                    parameters.Add("@AccuracyMeters", location.AccuracyMeters);
                    parameters.Add("@Source", location.Source);
                    parameters.Add("@Address", location.Address);
                    parameters.Add("@City", location.City);
                    parameters.Add("@State", location.State);
                    parameters.Add("@Country", location.Country);
                    parameters.Add("@PostalCode", location.PostalCode);
                    parameters.Add("@LocationType", location.LocationType);
                    parameters.Add("@DeviceInfo", location.DeviceInfo);
                    parameters.Add("@IPAddress", location.IPAddress);
                    parameters.Add("@CapturedAt", location.CapturedAt);
                    parameters.Add("@CompanyId", location.CompanyId);
                    parameters.Add("@UpdatedAt", location.UpdatedAt ?? DateTime.UtcNow);
                    parameters.Add("@UpdatedBy", location.UpdatedBy);

                    const string sql = @"
                        UPDATE Locations
                        SET UserId = @UserId,
                            UserName = @UserName,
                            Latitude = @Latitude,
                            Longitude = @Longitude,
                            AccuracyMeters = @AccuracyMeters,
                            Source = @Source,
                            Address = @Address,
                            City = @City,
                            State = @State,
                            Country = @Country,
                            PostalCode = @PostalCode,
                            LocationType = @LocationType,
                            DeviceInfo = @DeviceInfo,
                            IPAddress = @IPAddress,
                            CapturedAt = @CapturedAt,
                            CompanyId = @CompanyId,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE LocationId = @LocationId";

                    var rowsAffected = await conn.ExecuteAsync(sql, parameters);
                    if (rowsAffected == 0)
                        throw new KeyNotFoundException($"Location with ID {locationId} not found.");

                    location.LocationId = locationId;
                    return location;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update location {LocationId}.", locationId);
                throw;
            }
        }

        // ===== GET ALL =====
        public async Task<List<LocationModel>> GetAllLocationsAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM Locations
                        WHERE CompanyId = @CompanyId
                        ORDER BY CapturedAt DESC";

                    var locations = (await conn.QueryAsync<LocationModel>(sql, new { CompanyId = companyId })).ToList();
                    return locations;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all locations for company {CompanyId}.", companyId);
                throw;
            }
        }

        // ===== GET BY LOCATION ID =====
        public async Task<List<LocationModel>> GetLocationsByIdAsync(int? locationId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM Locations
                        WHERE (@LocationId IS NULL OR LocationId = @LocationId)
                          AND CompanyId = @CompanyId
                        ORDER BY CapturedAt DESC";

                    var locations = (await conn.QueryAsync<LocationModel>(sql, new { LocationId = locationId, CompanyId = companyId })).ToList();
                    return locations;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get locations by id {LocationId}, company {CompanyId}.", locationId, companyId);
                throw;
            }
        }

        // ===== GET BY EMPLOYEE ID =====
        public async Task<List<LocationModel>> GetLocationsByEmployeeIdAsync(int? employeeId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM Locations
                        WHERE (@EmployeeId IS NULL OR UserId = @EmployeeId)
                          AND CompanyId = @CompanyId
                        ORDER BY CapturedAt DESC";

                    var locations = (await conn.QueryAsync<LocationModel>(sql, new { EmployeeId = employeeId, CompanyId = companyId })).ToList();
                    return locations;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get locations for employee {EmployeeId}, company {CompanyId}.", employeeId, companyId);
                throw;
            }
        }
    }
}
