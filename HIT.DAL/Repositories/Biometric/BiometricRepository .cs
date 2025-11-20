using Dapper;
using HIT.DAL.Interfaces.Biometric;
using HIT.DAL.Models.Biometric;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Biometric
{
    public class BiometricRepository : IBiometricRepository
    {
        private readonly string _connectionString;

        public BiometricRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ==================== DEVICE OPERATIONS ====================

        public async Task<int> CreateDeviceAsync(BiometricDevice device)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    INSERT INTO BiometricDevices 
                    (DeviceCode, DeviceName, DeviceType, Manufacturer, ModelNumber, SerialNumber, 
                     IpAddress, Port, LocationId, ConnectionType, IsActive, ApiEndpoint, ApiKey, 
                     CompanyId, CreatedAt)
                    VALUES 
                    (@DeviceCode, @DeviceName, @DeviceType, @Manufacturer, @ModelNumber, @SerialNumber,
                     @IpAddress, @Port, @LocationId, @ConnectionType, @IsActive, @ApiEndpoint, @ApiKey,
                     @CompanyId, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                return await conn.QuerySingleAsync<int>(sql, device);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateDeviceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<BiometricDevice> GetDeviceByIdAsync(int deviceId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT * FROM BiometricDevices WHERE DeviceId = @DeviceId";
                return await conn.QueryFirstOrDefaultAsync<BiometricDevice>(sql, new { DeviceId = deviceId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetDeviceByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<BiometricDevice> GetDeviceByCodeAsync(string deviceCode, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT * FROM BiometricDevices WHERE DeviceCode = @DeviceCode AND CompanyId = @CompanyId";
                return await conn.QueryFirstOrDefaultAsync<BiometricDevice>(sql,
                    new { DeviceCode = deviceCode, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetDeviceByCodeAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<BiometricDevice>> GetAllDevicesAsync(int companyId, bool? isActive = null)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT * FROM BiometricDevices WHERE CompanyId = @CompanyId";

                if (isActive.HasValue)
                    sql += " AND IsActive = @IsActive";

                sql += " ORDER BY DeviceName";

                var result = await conn.QueryAsync<BiometricDevice>(sql,
                    new { CompanyId = companyId, IsActive = isActive });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllDevicesAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateDeviceAsync(BiometricDevice device)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    UPDATE BiometricDevices 
                    SET DeviceName = @DeviceName,
                        DeviceType = @DeviceType,
                        Manufacturer = @Manufacturer,
                        ModelNumber = @ModelNumber,
                        SerialNumber = @SerialNumber,
                        IpAddress = @IpAddress,
                        Port = @Port,
                        LocationId = @LocationId,
                        ConnectionType = @ConnectionType,
                        IsActive = @IsActive,
                        ApiEndpoint = @ApiEndpoint,
                        ApiKey = @ApiKey,
                        UpdatedAt = GETDATE()
                    WHERE DeviceId = @DeviceId";

                var rows = await conn.ExecuteAsync(sql, device);
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateDeviceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateDeviceLastSyncAsync(int deviceId, DateTime syncTime)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    UPDATE BiometricDevices 
                    SET LastSyncTime = @SyncTime, UpdatedAt = GETDATE() 
                    WHERE DeviceId = @DeviceId";

                var rows = await conn.ExecuteAsync(sql, new { DeviceId = deviceId, SyncTime = syncTime });
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateDeviceLastSyncAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteDeviceAsync(int deviceId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "DELETE FROM BiometricDevices WHERE DeviceId = @DeviceId";
                var rows = await conn.ExecuteAsync(sql, new { DeviceId = deviceId });
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteDeviceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        // ==================== MAPPING OPERATIONS ====================

        public async Task<int> CreateMappingAsync(EmployeeBiometricMapping mapping)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    INSERT INTO EmployeeBiometricMappings 
                    (EmployeeId, DeviceId, PayCode, BiometricUserId, IsEnrolled, EnrollmentDate, 
                     EnrollmentType, FingerIndex, IsActive, Notes, CreatedAt)
                    VALUES 
                    (@EmployeeId, @DeviceId, @PayCode, @BiometricUserId, @IsEnrolled, @EnrollmentDate,
                     @EnrollmentType, @FingerIndex, @IsActive, @Notes, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                return await conn.QuerySingleAsync<int>(sql, mapping);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateMappingAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeBiometricMapping> GetMappingByIdAsync(int mappingId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT * FROM EmployeeBiometricMappings WHERE MappingId = @MappingId";
                return await conn.QueryFirstOrDefaultAsync<EmployeeBiometricMapping>(sql,
                    new { MappingId = mappingId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetMappingByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeBiometricMapping> GetMappingByPayCodeAsync(string payCode, int deviceId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    SELECT * FROM EmployeeBiometricMappings 
                    WHERE PayCode = @PayCode AND DeviceId = @DeviceId AND IsActive = 1";

                return await conn.QueryFirstOrDefaultAsync<EmployeeBiometricMapping>(sql,
                    new { PayCode = payCode, DeviceId = deviceId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetMappingByPayCodeAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<EmployeeBiometricMapping>> GetMappingsByEmployeeAsync(int employeeId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT * FROM EmployeeBiometricMappings WHERE EmployeeId = @EmployeeId";
                var result = await conn.QueryAsync<EmployeeBiometricMapping>(sql,
                    new { EmployeeId = employeeId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetMappingsByEmployeeAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<EmployeeBiometricMapping>> GetMappingsByDeviceAsync(int deviceId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT * FROM EmployeeBiometricMappings WHERE DeviceId = @DeviceId";
                var result = await conn.QueryAsync<EmployeeBiometricMapping>(sql,
                    new { DeviceId = deviceId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetMappingsByDeviceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateMappingAsync(EmployeeBiometricMapping mapping)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    UPDATE EmployeeBiometricMappings 
                    SET PayCode = @PayCode,
                        BiometricUserId = @BiometricUserId,
                        IsEnrolled = @IsEnrolled,
                        EnrollmentDate = @EnrollmentDate,
                        EnrollmentType = @EnrollmentType,
                        FingerIndex = @FingerIndex,
                        IsActive = @IsActive,
                        Notes = @Notes,
                        UpdatedAt = GETDATE()
                    WHERE MappingId = @MappingId";

                var rows = await conn.ExecuteAsync(sql, mapping);
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateMappingAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteMappingAsync(int mappingId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "DELETE FROM EmployeeBiometricMappings WHERE MappingId = @MappingId";
                var rows = await conn.ExecuteAsync(sql, new { MappingId = mappingId });
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteMappingAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> MappingExistsAsync(string payCode, int deviceId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    SELECT COUNT(1) FROM EmployeeBiometricMappings 
                    WHERE PayCode = @PayCode AND DeviceId = @DeviceId";

                var count = await conn.ExecuteScalarAsync<int>(sql,
                    new { PayCode = payCode, DeviceId = deviceId });
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MappingExistsAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        // ==================== RAW LOG OPERATIONS ====================

        public async Task<long> SaveRawLogAsync(AttendanceRaw log)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    INSERT INTO AttendanceRaws 
                    (DeviceId, PayCode, PunchDateTime, PunchType, VerificationMode, VerificationState,
                     WorkCode, IsProcessed, ReceivedDateTime, DeviceResponse, CompanyId)
                    VALUES 
                    (@DeviceId, @PayCode, @PunchDateTime, @PunchType, @VerificationMode, @VerificationState,
                     @WorkCode, @IsProcessed, GETDATE(), @DeviceResponse, @CompanyId);
                    SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

                return await conn.QuerySingleAsync<long>(sql, log);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SaveRawLogAsync] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<BiometricDevice> GetDeviceByCodeWithoutCompanyAsync(string deviceCode)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM BiometricDevices WHERE DeviceCode = @DeviceCode";
            return await conn.QueryFirstOrDefaultAsync<BiometricDevice>(sql, new { DeviceCode = deviceCode });
        }
        public async Task<AttendanceRaw> GetRawLogByIdAsync(long rawLogId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT * FROM AttendanceRaws WHERE RawLogId = @RawLogId";
                return await conn.QueryFirstOrDefaultAsync<AttendanceRaw>(sql,
                    new { RawLogId = rawLogId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetRawLogByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<AttendanceRaw>> GetUnprocessedLogsAsync(int companyId, int? deviceId, int limit)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    SELECT TOP (@Limit) * FROM AttendanceRaws 
                    WHERE CompanyId = @CompanyId AND IsProcessed = 0";

                if (deviceId.HasValue)
                    sql += " AND DeviceId = @DeviceId";

                sql += " ORDER BY ReceivedDateTime ASC";

                var result = await conn.QueryAsync<AttendanceRaw>(sql,
                    new { CompanyId = companyId, DeviceId = deviceId, Limit = limit });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetUnprocessedLogsAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<AttendanceRaw>> GetRawLogsByDateRangeAsync(int companyId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    SELECT * FROM AttendanceRaws 
                    WHERE CompanyId = @CompanyId 
                      AND PunchDateTime >= @FromDate 
                      AND PunchDateTime <= @ToDate
                    ORDER BY PunchDateTime DESC";

                var result = await conn.QueryAsync<AttendanceRaw>(sql,
                    new { CompanyId = companyId, FromDate = fromDate, ToDate = toDate });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetRawLogsByDateRangeAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateRawLogProcessedAsync(long rawLogId, bool isProcessed, int? attendanceId, string errorMessage)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
                    UPDATE AttendanceRaws 
                    SET IsProcessed = @IsProcessed, 
                        ProcessedAttendanceId = @AttendanceId, 
                        ErrorMessage = @ErrorMessage,
                        ProcessedDateTime = GETDATE()
                    WHERE RawLogId = @RawLogId";

                var rows = await conn.ExecuteAsync(sql, new
                {
                    RawLogId = rawLogId,
                    IsProcessed = isProcessed,
                    AttendanceId = attendanceId,
                    ErrorMessage = errorMessage
                });
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateRawLogProcessedAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<int> GetUnprocessedCountAsync(int companyId, int? deviceId = null)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = "SELECT COUNT(*) FROM AttendanceRaws WHERE CompanyId = @CompanyId AND IsProcessed = 0";

                if (deviceId.HasValue)
                    sql += " AND DeviceId = @DeviceId";

                return await conn.ExecuteScalarAsync<int>(sql,
                    new { CompanyId = companyId, DeviceId = deviceId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetUnprocessedCountAsync] ERROR: {ex.Message}");
                throw;
            }
        }
    }
}
