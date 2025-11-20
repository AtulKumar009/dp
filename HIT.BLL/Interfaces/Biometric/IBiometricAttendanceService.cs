using HIT.Common.DTOs.Biometric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Biometric
{
  
        public interface IBiometricAttendanceService
        {
            // ==================== ATTENDANCE PROCESSING ====================
            Task<AttendanceProcessResponse> ProcessDeviceAttendanceAsync(DeviceAttendanceRequest request);
            Task<AttendanceProcessResponse> ProcessBulkAttendanceAsync(BulkDeviceAttendanceRequest request);
            Task<AttendanceProcessResponse> RetryFailedLogsAsync(DateTime? fromDate, DateTime? toDate);

            // ==================== DEVICE MANAGEMENT ====================
            Task<int> CreateDeviceAsync(RegisterDeviceRequest request);
            Task<DeviceResponse> GetDeviceByCodeAsync(string deviceCode);
            Task<List<DeviceResponse>> GetAllDevicesAsync( bool? isActive = null);
            Task<bool> UpdateDeviceAsync(int deviceId, RegisterDeviceRequest request);
            Task<bool> DeleteDeviceAsync(int deviceId);
            Task<DeviceTestResponse> TestDeviceConnectionAsync(string deviceCode);

            // ==================== MAPPING MANAGEMENT ====================
            Task<int> CreateMappingAsync(CreateMappingRequest request);
            Task<MappingResponse> GetMappingByIdAsync(int mappingId);
            Task<List<MappingResponse>> GetMappingsByEmployeeAsync(int employeeId);
            Task<List<MappingResponse>> GetMappingsByDeviceAsync(int deviceId);
            Task<bool> UpdateMappingAsync(int mappingId, CreateMappingRequest request);
            Task<bool> DeleteMappingAsync(int mappingId);

            // ==================== RAW LOG MANAGEMENT ====================
            Task<List<RawLogResponse>> GetUnprocessedLogsAsync(int? deviceId, int limit);
            Task<int> GetUnprocessedCountAsync(int? deviceId = null);

        // ==================== SYNC OPERATIONS ====================
        Task<SyncResponse> ManualSyncDeviceAsync(string deviceCode, DateTime? fromDate, DateTime? toDate);
    }
}


