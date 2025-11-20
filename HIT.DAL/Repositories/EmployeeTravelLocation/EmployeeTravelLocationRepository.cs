using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.EmployeeTravelLocation;
using HIT.DAL.Models.EmployeeTravelLocation;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.EmployeeTravelLocation
{
    public class EmployeeTravelLocationRepository : BaseRepository, IEmployeeTravelLocationRepository
    {
        private readonly ILogger<EmployeeTravelLocationRepository> _logger;

        public EmployeeTravelLocationRepository(ILogger<EmployeeTravelLocationRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }

        public async Task<int> InsertEmployeeTravelLocationAsync(EmployeeTravelLocationModel model)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = @"
                        INSERT INTO EmployeeTravelLocations
                        (EmployeeId, StartLatitude, StartLongitude, StartAddress, StartDate, EndLatitude, EndLongitude, EndAddress, EndDate, Purpose, DeviceInfo, IPAddress, CompanyId, CreatedAt, CreatedBy)
                        VALUES (@EmployeeId, @StartLatitude, @StartLongitude, @StartAddress, @StartDate, @EndLatitude, @EndLongitude, @EndAddress, @EndDate, @Purpose, @DeviceInfo, @IPAddress, @CompanyId, @CreatedAt, @CreatedBy);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    var id = await connection.QuerySingleAsync<int>(sql, model);
                    return id;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inserting EmployeeTravelLocation for Employee {EmployeeId}", model.EmployeeId);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeTravelLocationModel>> GetTravelLocationsByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM EmployeeTravelLocations WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId ORDER BY StartDate DESC";
                    return await connection.QueryAsync<EmployeeTravelLocationModel>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching travel locations for EmployeeId {EmployeeId}, CompanyId {CompanyId}", employeeId, companyId);
                throw;
            }
        }
        public async Task<bool> UpdateEmployeeTravelLocationAsync(int id, EmployeeTravelLocationModel model)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = @"UPDATE EmployeeTravelLocations SET
                                EndLatitude = @EndLatitude,
                                EndLongitude = @EndLongitude,
                                EndAddress = @EndAddress,
                                EndDate = @EndDate,
                                Purpose = @Purpose,
                                DeviceInfo = @DeviceInfo,
                                IPAddress = @IPAddress
                            WHERE Id = @Id";
                    int affected = await connection.ExecuteAsync(sql, new
                    {
                        Id = id,
                        EndLatitude = model.EndLatitude,
                        EndLongitude = model.EndLongitude,
                        EndAddress = model.EndAddress,
                        EndDate = model.EndDate,
                        Purpose = model.Purpose,
                        DeviceInfo = model.DeviceInfo,
                        IPAddress = model.IPAddress
                    });
                    return affected > 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating travel location Id {Id}", id);
                throw;
            }
        }
        public async Task<EmployeeTravelLocationModel?> GetTravelLocationByIdAsync(int id, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM EmployeeTravelLocations WHERE Id = @Id AND CompanyId = @CompanyId";
                    return await connection.QuerySingleOrDefaultAsync<EmployeeTravelLocationModel>(sql, new { Id = id, CompanyId = companyId });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching travel location by Id {Id}, CompanyId {CompanyId}", id, companyId);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeTravelLocationModel>> GetTravelLocationsByEmployeeAndDateAsync(int employeeId, DateTime startDate, DateTime endDate, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = @"SELECT * FROM EmployeeTravelLocations 
                                         WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId 
                                         AND StartDate >= @StartDate AND EndDate <= @EndDate
                                         ORDER BY StartDate ASC";
                    return await connection.QueryAsync<EmployeeTravelLocationModel>(sql, new { EmployeeId = employeeId, CompanyId = companyId, StartDate = startDate, EndDate = endDate });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching travel locations for EmployeeId {EmployeeId} in date range, CompanyId {CompanyId}", employeeId, companyId);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeTravelLocationModel>> GetAllTravelLocationsAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM EmployeeTravelLocations WHERE CompanyId = @CompanyId ORDER BY StartDate DESC";
                    var allTrips = await connection.QueryAsync<EmployeeTravelLocationModel>(sql, new { CompanyId = companyId });
                    if (!allTrips.Any())
                    {
                        _logger.LogWarning("No travel locations found for CompanyId {CompanyId}.", companyId);
                    }
                    return allTrips;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all travel locations for CompanyId {CompanyId}", companyId);
                throw;
            }
        }
    }
}
