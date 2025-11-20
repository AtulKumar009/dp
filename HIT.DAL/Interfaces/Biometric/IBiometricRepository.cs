using HIT.DAL.Models.Biometric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Biometric
{
    public interface IBiometricRepository
    {
        // ==================== DEVICE OPERATIONS ====================
        Task<int> CreateDeviceAsync(BiometricDevice device);
        Task<BiometricDevice> GetDeviceByIdAsync(int deviceId);
        Task<BiometricDevice> GetDeviceByCodeAsync(string deviceCode, int companyId);
        Task<List<BiometricDevice>> GetAllDevicesAsync(int companyId, bool? isActive = null);
        Task<bool> UpdateDeviceAsync(BiometricDevice device);
        Task<bool> UpdateDeviceLastSyncAsync(int deviceId, DateTime syncTime);
        Task<bool> DeleteDeviceAsync(int deviceId);

        // ==================== MAPPING OPERATIONS ====================
        Task<int> CreateMappingAsync(EmployeeBiometricMapping mapping);
        Task<EmployeeBiometricMapping> GetMappingByIdAsync(int mappingId);
        Task<EmployeeBiometricMapping> GetMappingByPayCodeAsync(string payCode, int deviceId);
        Task<List<EmployeeBiometricMapping>> GetMappingsByEmployeeAsync(int employeeId);
        Task<List<EmployeeBiometricMapping>> GetMappingsByDeviceAsync(int deviceId);
        Task<bool> UpdateMappingAsync(EmployeeBiometricMapping mapping);
        Task<bool> DeleteMappingAsync(int mappingId);
        Task<bool> MappingExistsAsync(string payCode, int deviceId);

        // ==================== RAW LOG OPERATIONS ====================
        Task<long> SaveRawLogAsync(AttendanceRaw log);
        Task<AttendanceRaw> GetRawLogByIdAsync(long rawLogId);
        Task<List<AttendanceRaw>> GetUnprocessedLogsAsync(int companyId, int? deviceId, int limit);
        Task<List<AttendanceRaw>> GetRawLogsByDateRangeAsync(int companyId, DateTime fromDate, DateTime toDate);
        Task<bool> UpdateRawLogProcessedAsync(long rawLogId, bool isProcessed, int? attendanceId, string errorMessage);
        Task<int> GetUnprocessedCountAsync(int companyId, int? deviceId = null);
        Task<BiometricDevice> GetDeviceByCodeWithoutCompanyAsync(string deviceCode);

    }
}
