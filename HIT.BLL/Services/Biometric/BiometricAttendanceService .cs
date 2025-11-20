using DocumentFormat.OpenXml.Spreadsheet;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Attendance;
using HIT.BLL.Interfaces.Biometric;
using HIT.Common.DTOs.Attendance;
using HIT.Common.DTOs.Biometric;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Biometric;
using HIT.DAL.Models.Biometric;
using HIT.DAL.Models.ShiftModles;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Biometric
{
    public class BiometricAttendanceService : IBiometricAttendanceService
    {
        private readonly IBiometricRepository _biometricRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IAttendanceService _attendanceService;
        private readonly IShiftService _shiftService;
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<BiometricAttendanceService> _logger;

        public BiometricAttendanceService(
            IBiometricRepository biometricRepo,
            IAttendanceService attendanceService,
            IEmployeeService employeeService,
            IHttpContextAccessor httpContextAccessor,
            IShiftService shiftService,
            ITokenHelper tokenHelper,
            ILogger<BiometricAttendanceService> logger)
        {
            _biometricRepo = biometricRepo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _attendanceService = attendanceService;
            _employeeService = employeeService;
            _logger = logger;
            _shiftService = shiftService;
        }

        // ==================== ATTENDANCE PROCESSING ====================

        public async Task<AttendanceProcessResponse> ProcessDeviceAttendanceAsync(DeviceAttendanceRequest request)
        {
            var result = new AttendanceProcessResponse
            {
                Errors = new List<AttendanceProcessError>()
            };

            try
            {
                _logger.LogInformation(
                    "[ProcessDeviceAttendance] Starting attendance processing for PayCode: {PayCode}, Device: {DeviceCode}, Time: {PunchTime}",
                    request.PayCode, request.DeviceCode, request.PunchDateTime);

                // Step 1: Get device first to determine company context
                var device = await _biometricRepo.GetDeviceByCodeWithoutCompanyAsync(request.DeviceCode);

                if (device == null || !device.IsActive)
                {
                    _logger.LogWarning(
                        "[ProcessDeviceAttendance] Device {DeviceCode} not found or inactive",
                        request.DeviceCode);

                    result.Success = false;
                    result.Message = $"Device {request.DeviceCode} not found or inactive";
                    result.FailedCount = 1;
                    return result;
                }

                int companyId = device.CompanyId;
                _logger.LogInformation(
                    "[ProcessDeviceAttendance] Device found: {DeviceName} (ID: {DeviceId}), CompanyId: {CompanyId}",
                    device.DeviceName, device.DeviceId, companyId);

                // Step 2: Save raw log first (audit trail)
                try
                {
                    var rawLog = new AttendanceRaw
                    {
                        DeviceId = device.DeviceId,
                        PayCode = request.PayCode,
                        PunchDateTime = request.PunchDateTime,
                        PunchType = request.PunchType,
                        VerificationMode = request.VerificationMode ?? "Unknown",
                        VerificationState = request.VerificationState,
                        WorkCode = request.WorkCode,
                        IsProcessed = false,
                        DeviceResponse = System.Text.Json.JsonSerializer.Serialize(request),
                        CompanyId = companyId
                    };

                    var rawLogId = await _biometricRepo.SaveRawLogAsync(rawLog);
                    _logger.LogInformation(
                        "[ProcessDeviceAttendance] Raw log saved with ID: {RawLogId}",
                        rawLogId);

                    // Step 3: Find employee mapping using PayCode
                    var mapping = await _biometricRepo.GetMappingByPayCodeAsync(request.PayCode, device.DeviceId);

                    if (mapping == null)
                    {
                        var errorMsg = $"No employee mapping found for PayCode: {request.PayCode} on Device: {device.DeviceName}";
                        _logger.LogWarning("[ProcessDeviceAttendance] {ErrorMessage}", errorMsg);

                        await _biometricRepo.UpdateRawLogProcessedAsync(rawLogId, false, null, errorMsg);

                        result.Success = false;
                        result.Message = errorMsg;
                        result.FailedCount = 1;
                        result.Errors.Add(new AttendanceProcessError
                        {
                            PayCode = request.PayCode,
                            PunchDateTime = request.PunchDateTime,
                            ErrorReason = errorMsg
                        });
                        return result;
                    }

                    _logger.LogInformation(
                        "[ProcessDeviceAttendance] Employee mapping found: EmployeeId: {EmployeeId}, MappingId: {MappingId}",
                        mapping.EmployeeId, mapping.MappingId);

                    // Step 4: Get employee details
                    var employee = await _employeeService.GetByIdAsync(mapping.EmployeeId);
                    if (employee == null)
                    {
                        var errorMsg = $"Employee with ID {mapping.EmployeeId} not found";
                        _logger.LogError("[ProcessDeviceAttendance] {ErrorMessage}", errorMsg);

                        await _biometricRepo.UpdateRawLogProcessedAsync(rawLogId, false, null, errorMsg);

                        result.Success = false;
                        result.Message = errorMsg;
                        result.FailedCount = 1;
                        return result;
                    }

                    _logger.LogInformation(
                        "[ProcessDeviceAttendance] Employee found: {EmployeeName} ({EmployeeCode}), CompanyId: {EmployeeCompanyId}",
                        employee.FullName, employee.EmployeeCode, employee.CompanyId);

                    // Validate employee belongs to same company as device
                    if (employee.CompanyId != companyId)
                    {
                        var errorMsg = $"Employee {employee.EmployeeCode} does not belong to device's company (Employee CompanyId: {employee.CompanyId}, Device CompanyId: {companyId})";
                        _logger.LogError("[ProcessDeviceAttendance] Company mismatch: {ErrorMessage}", errorMsg);

                        await _biometricRepo.UpdateRawLogProcessedAsync(rawLogId, false, null, errorMsg);

                        result.Success = false;
                        result.Message = errorMsg;
                        result.FailedCount = 1;
                        return result;
                    }
                    var shift = await _shiftService.GetShiftByEmployeeIdAsync(employee.Id);
                    int? shiftId = shift?.Id;
                    if (shiftId == null)
                    {
                        _logger.LogWarning(
                            "[ProcessDeviceAttendance] No active shift found for EmployeeId: {EmployeeId}",
                            employee.Id);
                    }
                    else
                    {
                        _logger.LogInformation(
                            "[ProcessDeviceAttendance] Shift assigned: {ShiftName} (ID: {ShiftId}) for EmployeeId: {EmployeeId}",
                            shift.ShiftName, shiftId, employee.Id);
                    }


                    // Step 5: Determine punch type if not provided
                    string finalPunchType = request.PunchType;
                    if (string.IsNullOrEmpty(finalPunchType))
                    {
                        _logger.LogInformation(
                            "[ProcessDeviceAttendance] Punch type not provided, auto-determining...");

                        var todayAttendances = await _attendanceService.GetAttendancesByEmployeeIdAndDateAsync(
                            mapping.EmployeeId,
                            request.PunchDateTime.Date);

                        var lastPunch = todayAttendances
                            .OrderByDescending(a => a.InTime ?? a.OutTime)
                            .FirstOrDefault();

                        finalPunchType = (lastPunch == null || lastPunch.PunchType == "OUT") ? "IN" : "OUT";

                        _logger.LogInformation(
                            "[ProcessDeviceAttendance] Auto-determined punch type: {PunchType} (Last punch: {LastPunchType})",
                            finalPunchType, lastPunch?.PunchType ?? "None");
                    }

                    // Step 6: Create attendance using your existing service
                    _logger.LogInformation(
                        "[ProcessDeviceAttendance] Creating attendance record for EmployeeId: {EmployeeId}, Type: {PunchType}",
                        mapping.EmployeeId, finalPunchType);

                    var attendanceRequest = new CreateAttendanceRequest
                    {
                        EmployeeId = mapping.EmployeeId,
                        AttendanceDate = request.PunchDateTime,
                        InTime = string.Equals(finalPunchType, "IN", StringComparison.OrdinalIgnoreCase)
    ? request.PunchDateTime
    : (DateTime?)null,

                        OutTime = string.Equals(finalPunchType, "OUT", StringComparison.OrdinalIgnoreCase)
    ? request.PunchDateTime
    : (DateTime?)null,
                        PunchTypeCode = finalPunchType,
                        Status = "Present",
                        WorkType = "Regular",
                        ShiftId = shiftId, // ✅ Get from employee
                        DeviceId = device.DeviceId,  // ✅ Add DeviceId
                        VerificationMode = request.VerificationMode ?? "Unknown"  // ✅ Add VerificationMode
                    };

                    var attendanceResponse = await _attendanceService.CreateAttendanceAsync(
     attendanceRequest,
     latitude: null,
     longitude: null,
     source: $"Biometric-{device.Manufacturer}",
     deviceInfo: $"{device.DeviceName} ({device.ModelNumber})",
     remarks: $"Verified via {request.VerificationMode}"
 );
                    
                    _logger.LogInformation(
                        "[ProcessDeviceAttendance] Attendance created successfully. AttendanceId: {AttendanceId}",
                        attendanceResponse.AttendanceId);

                    // Step 7: Mark raw log as processed
                    await _biometricRepo.UpdateRawLogProcessedAsync(
                        rawLogId,
                        true,
                        attendanceResponse.AttendanceId,
                        null);

                    // Step 8: Update device last sync time
                    await _biometricRepo.UpdateDeviceLastSyncAsync(device.DeviceId, DateTime.Now);

                    result.Success = true;
                    result.Message = "Attendance processed successfully";
                    result.ProcessedCount = 1;

                    _logger.LogInformation(
                        "[ProcessDeviceAttendance] SUCCESS - Employee: {EmployeeName} ({EmployeeCode}), " +
                        "PayCode: {PayCode}, Time: {PunchTime}, Type: {PunchType}, Company: {CompanyId}, AttendanceId: {AttendanceId}",
                        employee.FullName, employee.EmployeeCode, request.PayCode,
                        request.PunchDateTime, finalPunchType, companyId, attendanceResponse.AttendanceId);

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "[ProcessDeviceAttendance] Error during attendance processing. " +
                        "PayCode: {PayCode}, Device: {DeviceCode}, Time: {PunchTime}. Error: {ErrorMessage}",
                        request.PayCode, request.DeviceCode, request.PunchDateTime, ex.Message);

                    result.Success = false;
                    result.Message = $"Error: {ex.Message}";
                    result.FailedCount = 1;
                    return result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[ProcessDeviceAttendance] CRITICAL ERROR at top level. " +
                    "PayCode: {PayCode}, Device: {DeviceCode}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    request.PayCode, request.DeviceCode, ex.Message, ex.StackTrace);

                result.Success = false;
                result.Message = $"Critical error: {ex.Message}";
                result.FailedCount = 1;
                return result;
            }
        }

        public async Task<AttendanceProcessResponse> ProcessBulkAttendanceAsync(BulkDeviceAttendanceRequest request)
        {
            var result = new AttendanceProcessResponse
            {
                ProcessedCount = 0,
                FailedCount = 0,
                Errors = new List<AttendanceProcessError>()
            };

            try
            {
                

                foreach (var log in request.AttendanceLogs)
                {
                    try
                    {
                        log.DeviceCode = request.DeviceCode;
                        var singleResult = await ProcessDeviceAttendanceAsync(log);

                        if (singleResult.Success)
                            result.ProcessedCount++;
                        else
                        {
                            result.FailedCount++;
                            if (singleResult.Errors != null)
                                result.Errors.AddRange(singleResult.Errors);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "[ProcessBulkAttendance] Error processing single log. " +
                            "PayCode: {PayCode}, Time: {PunchTime}. Error: {ErrorMessage}",
                            log.PayCode, log.PunchDateTime, ex.Message);

                        result.FailedCount++;
                        result.Errors.Add(new AttendanceProcessError
                        {
                            PayCode = log.PayCode,
                            PunchDateTime = log.PunchDateTime,
                            ErrorReason = ex.Message
                        });
                    }
                }

                result.Success = result.ProcessedCount > 0;
                result.Message = $"Bulk import: {result.ProcessedCount} processed, {result.FailedCount} failed";

                _logger.LogInformation(
                    "[ProcessBulkAttendance] Bulk processing completed. " +
                    "Device: {DeviceCode}, Processed: {ProcessedCount}, Failed: {FailedCount}",
                    request.DeviceCode, result.ProcessedCount, result.FailedCount);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[ProcessBulkAttendance] CRITICAL ERROR during bulk processing. " +
                    "Device: {DeviceCode}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    request.DeviceCode, ex.Message, ex.StackTrace);

                result.Success = false;
                result.Message = $"Critical error during bulk processing: {ex.Message}";
                return result;
            }
        }

        public async Task<AttendanceProcessResponse> RetryFailedLogsAsync(DateTime? fromDate, DateTime? toDate)
        {
            var result = new AttendanceProcessResponse
            {
                ProcessedCount = 0,
                FailedCount = 0,
                Errors = new List<AttendanceProcessError>()
            };

            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[RetryFailedLogs] Starting retry for CompanyId: {CompanyId}, " +
                    "FromDate: {FromDate}, ToDate: {ToDate}",
                    companyId, fromDate, toDate);

                var failedLogs = await _biometricRepo.GetUnprocessedLogsAsync(companyId, null, 1000);

                _logger.LogInformation(
                    "[RetryFailedLogs] Found {TotalCount} unprocessed logs",
                    failedLogs.Count);

                // Filter by date if provided
                if (fromDate.HasValue)
                    failedLogs = failedLogs.Where(l => l.PunchDateTime >= fromDate.Value).ToList();

                if (toDate.HasValue)
                    failedLogs = failedLogs.Where(l => l.PunchDateTime <= toDate.Value).ToList();

                _logger.LogInformation(
                    "[RetryFailedLogs] After date filtering: {FilteredCount} logs to retry",
                    failedLogs.Count);

                foreach (var log in failedLogs)
                {
                    try
                    {
                        var device = await _biometricRepo.GetDeviceByIdAsync(log.DeviceId);
                        if (device == null)
                        {
                            _logger.LogWarning(
                                "[RetryFailedLogs] Device not found for RawLogId: {RawLogId}, DeviceId: {DeviceId}",
                                log.RawLogId, log.DeviceId);
                            continue;
                        }

                        var request = new DeviceAttendanceRequest
                        {
                            DeviceCode = device.DeviceCode,
                            PayCode = log.PayCode,
                            PunchDateTime = log.PunchDateTime,
                            PunchType = log.PunchType,
                            VerificationMode = log.VerificationMode,
                            VerificationState = log.VerificationState,
                            WorkCode = log.WorkCode
                        };

                        var singleResult = await ProcessDeviceAttendanceAsync(request);

                        if (singleResult.Success)
                            result.ProcessedCount++;
                        else
                            result.FailedCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "[RetryFailedLogs] Error retrying RawLogId: {RawLogId}, " +
                            "PayCode: {PayCode}. Error: {ErrorMessage}",
                            log.RawLogId, log.PayCode, ex.Message);

                        result.FailedCount++;
                    }
                }

                result.Success = true;
                result.Message = $"Retry completed: {result.ProcessedCount} processed, {result.FailedCount} failed";

                _logger.LogInformation(
                    "[RetryFailedLogs] Retry completed. " +
                    "Processed: {ProcessedCount}, Failed: {FailedCount}",
                    result.ProcessedCount, result.FailedCount);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[RetryFailedLogs] CRITICAL ERROR during retry. " +
                    "Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);

                result.Success = false;
                result.Message = $"Critical error during retry: {ex.Message}";
                return result;
            }
        }

        // ==================== DEVICE MANAGEMENT ====================

        public async Task<int> CreateDeviceAsync(RegisterDeviceRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[CreateDevice] Creating device: {DeviceCode}, {DeviceName}, CompanyId: {CompanyId}",
                    request.DeviceCode, request.DeviceName, companyId);

                var device = new BiometricDevice
                {
                    DeviceCode = request.DeviceCode,
                    DeviceName = request.DeviceName,
                    DeviceType = request.DeviceType,
                    Manufacturer = request.Manufacturer,
                    ModelNumber = request.ModelNumber,
                    SerialNumber = request.SerialNumber,
                    IpAddress = request.IpAddress,
                    Port = request.Port ?? 4370,
                    LocationId = request.LocationId,
                    ConnectionType = request.ConnectionType,
                    IsActive = true,
                    ApiEndpoint = request.ApiEndpoint,
                    ApiKey = request.ApiKey,
                    CompanyId = companyId
                };

                var deviceId = await _biometricRepo.CreateDeviceAsync(device);

                _logger.LogInformation(
                    "[CreateDevice] Device created successfully. DeviceId: {DeviceId}, DeviceCode: {DeviceCode}",
                    deviceId, request.DeviceCode);

                return deviceId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[CreateDevice] ERROR creating device. " +
                    "DeviceCode: {DeviceCode}, DeviceName: {DeviceName}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    request.DeviceCode, request.DeviceName, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<DeviceResponse> GetDeviceByCodeAsync(string deviceCode)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[GetDeviceByCode] Fetching device: {DeviceCode}, CompanyId: {CompanyId}",
                    deviceCode, companyId);

                var device = await _biometricRepo.GetDeviceByCodeAsync(deviceCode, companyId);

                if (device == null)
                {
                    _logger.LogWarning(
                        "[GetDeviceByCode] Device not found: {DeviceCode}, CompanyId: {CompanyId}",
                        deviceCode, companyId);
                    return null;
                }

                return new DeviceResponse
                {
                    DeviceId = device.DeviceId,
                    DeviceCode = device.DeviceCode,
                    DeviceName = device.DeviceName,
                    DeviceType = device.DeviceType,
                    Manufacturer = device.Manufacturer,
                    ModelNumber = device.ModelNumber,
                    IpAddress = device.IpAddress,
                    Port = device.Port,
                    ConnectionType = device.ConnectionType,
                    IsActive = device.IsActive,
                    LastSyncTime = device.LastSyncTime
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetDeviceByCode] ERROR fetching device. " +
                    "DeviceCode: {DeviceCode}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceCode, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<List<DeviceResponse>> GetAllDevicesAsync(bool? isActive = null)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[GetAllDevices] Fetching devices for CompanyId: {CompanyId}, IsActive: {IsActive}",
                    companyId, isActive);

                var devices = await _biometricRepo.GetAllDevicesAsync(companyId, isActive);

                _logger.LogInformation(
                    "[GetAllDevices] Found {DeviceCount} devices",
                    devices.Count);

                return devices.Select(d => new DeviceResponse
                {
                    DeviceId = d.DeviceId,
                    DeviceCode = d.DeviceCode,
                    DeviceName = d.DeviceName,
                    DeviceType = d.DeviceType,
                    Manufacturer = d.Manufacturer,
                    ModelNumber = d.ModelNumber,
                    IpAddress = d.IpAddress,
                    Port = d.Port,
                    ConnectionType = d.ConnectionType,
                    IsActive = d.IsActive,
                    LastSyncTime = d.LastSyncTime
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetAllDevices] ERROR fetching devices. " +
                    "Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<bool> UpdateDeviceAsync(int deviceId, RegisterDeviceRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[UpdateDevice] Updating device: DeviceId: {DeviceId}, CompanyId: {CompanyId}",
                    deviceId, companyId);

                var device = await _biometricRepo.GetDeviceByIdAsync(deviceId);

                if (device == null || device.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[UpdateDevice] Device not found or access denied. DeviceId: {DeviceId}, CompanyId: {CompanyId}",
                        deviceId, companyId);
                    return false;
                }

                device.DeviceName = request.DeviceName;
                device.DeviceType = request.DeviceType;
                device.Manufacturer = request.Manufacturer;
                device.ModelNumber = request.ModelNumber;
                device.SerialNumber = request.SerialNumber;
                device.IpAddress = request.IpAddress;
                device.Port = request.Port;
                device.LocationId = request.LocationId;
                device.ConnectionType = request.ConnectionType;
                device.ApiEndpoint = request.ApiEndpoint;
                device.ApiKey = request.ApiKey;

                var result = await _biometricRepo.UpdateDeviceAsync(device);

                _logger.LogInformation(
                    "[UpdateDevice] Device updated. DeviceId: {DeviceId}, Success: {Success}",
                    deviceId, result);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[UpdateDevice] ERROR updating device. " +
                    "DeviceId: {DeviceId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<bool> DeleteDeviceAsync(int deviceId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[DeleteDevice] Deleting device: DeviceId: {DeviceId}, CompanyId: {CompanyId}",
                    deviceId, companyId);

                var device = await _biometricRepo.GetDeviceByIdAsync(deviceId);

                if (device == null || device.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[DeleteDevice] Device not found or access denied. DeviceId: {DeviceId}, CompanyId: {CompanyId}",
                        deviceId, companyId);
                    return false;
                }

                var result = await _biometricRepo.DeleteDeviceAsync(deviceId);

                _logger.LogInformation(
                    "[DeleteDevice] Device deleted. DeviceId: {DeviceId}, Success: {Success}",
                    deviceId, result);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[DeleteDevice] ERROR deleting device. " +
                    "DeviceId: {DeviceId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<DeviceTestResponse> TestDeviceConnectionAsync(string deviceCode)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[TestDeviceConnection] Testing connection: DeviceCode: {DeviceCode}, CompanyId: {CompanyId}",
                    deviceCode, companyId);

                var device = await _biometricRepo.GetDeviceByCodeAsync(deviceCode, companyId);

                if (device == null)
                {
                    _logger.LogWarning(
                        "[TestDeviceConnection] Device not found: {DeviceCode}",
                        deviceCode);

                    return new DeviceTestResponse
                    {
                        Success = false,
                        Message = "Device not found"
                    };
                }

                bool isConnected = false;

                try
                {
                    if (device.ConnectionType == "TCP/IP")
                    {
                        _logger.LogInformation(
                            "[TestDeviceConnection] Attempting TCP/IP connection to {IpAddress}:{Port}",
                            device.IpAddress, device.Port);

                        using var client = new System.Net.Sockets.TcpClient();
                        var result = client.BeginConnect(device.IpAddress, device.Port ?? 4370, null, null);
                        isConnected = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));

                        if (isConnected)
                            client.EndConnect(result);

                        _logger.LogInformation(
                            "[TestDeviceConnection] Connection test result: {IsConnected}",
                            isConnected);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "[TestDeviceConnection] Connection test failed for {DeviceName}. " +
                        "Error: {ErrorMessage}",
                        device.DeviceName, ex.Message);
                }

                return new DeviceTestResponse
                {
                    Success = isConnected,
                    Message = isConnected ? "Device is reachable" : "Device is not reachable",
                    DeviceName = device.DeviceName,
                    IpAddress = device.IpAddress,
                    Port = device.Port,
                    ConnectionType = device.ConnectionType
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[TestDeviceConnection] ERROR testing device connection. " +
                    "DeviceCode: {DeviceCode}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceCode, ex.Message, ex.StackTrace);
                throw;
            }
        }

        // ==================== MAPPING MANAGEMENT ====================

        public async Task<int> CreateMappingAsync(CreateMappingRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[CreateMapping] Creating mapping: EmployeeId: {EmployeeId}, DeviceId: {DeviceId}, " +
                    "PayCode: {PayCode}, CompanyId: {CompanyId}",
                    request.EmployeeId, request.DeviceId, request.PayCode, companyId);

                // Validate device belongs to company
                var device = await _biometricRepo.GetDeviceByIdAsync(request.DeviceId);
                if (device == null || device.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[CreateMapping] Device validation failed. DeviceId: {DeviceId}, CompanyId: {CompanyId}",
                        request.DeviceId, companyId);
                    throw new UnauthorizedAccessException("Device not found or does not belong to your company");
                }

                // Validate employee belongs to company
                var employee = await _employeeService.GetByIdAsync(request.EmployeeId);
                if (employee == null || employee.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[CreateMapping] Employee validation failed. EmployeeId: {EmployeeId}, CompanyId: {CompanyId}",
                        request.EmployeeId, companyId);
                    throw new UnauthorizedAccessException("Employee not found or does not belong to your company");
                }

                var mapping = new EmployeeBiometricMapping
                {
                    EmployeeId = request.EmployeeId,
                    DeviceId = request.DeviceId,
                    PayCode = request.PayCode,
                    IsEnrolled = request.IsEnrolled,
                    EnrollmentType = request.EnrollmentType,
                    FingerIndex = request.FingerIndex,
                    IsActive = true,
                    EnrollmentDate = DateTime.Now,
                    Notes = request.Notes
                };

                var mappingId = await _biometricRepo.CreateMappingAsync(mapping);

                _logger.LogInformation(
                    "[CreateMapping] Mapping created successfully. MappingId: {MappingId}",
                    mappingId);

                return mappingId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[CreateMapping] ERROR creating mapping. " +
                    "EmployeeId: {EmployeeId}, DeviceId: {DeviceId}, PayCode: {PayCode}. " +
                    "Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    request.EmployeeId, request.DeviceId, request.PayCode, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<MappingResponse> GetMappingByIdAsync(int mappingId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[GetMappingById] Fetching mapping: MappingId: {MappingId}, CompanyId: {CompanyId}",
                    mappingId, companyId);

                var mapping = await _biometricRepo.GetMappingByIdAsync(mappingId);
                if (mapping == null)
                {
                    _logger.LogWarning(
                        "[GetMappingById] Mapping not found: MappingId: {MappingId}",
                        mappingId);
                    return null;
                }

                var employee = await _employeeService.GetByIdAsync(mapping.EmployeeId);
                var device = await _biometricRepo.GetDeviceByIdAsync(mapping.DeviceId);

                // Security check
                if (device?.CompanyId != companyId || employee?.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[GetMappingById] Access denied. MappingId: {MappingId}, CompanyId: {CompanyId}",
                        mappingId, companyId);
                    return null;
                }

                return new MappingResponse
                {
                    MappingId = mapping.MappingId,
                    EmployeeId = mapping.EmployeeId,
                    EmployeeCode = employee?.EmployeeCode,
                    EmployeeName = employee?.FullName,
                    DeviceId = mapping.DeviceId,
                    DeviceCode = device?.DeviceCode,
                    DeviceName = device?.DeviceName,
                    PayCode = mapping.PayCode,
                    IsEnrolled = mapping.IsEnrolled,
                    EnrollmentDate = mapping.EnrollmentDate,
                    EnrollmentType = mapping.EnrollmentType,
                    IsActive = mapping.IsActive
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetMappingById] ERROR fetching mapping. " +
                    "MappingId: {MappingId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    mappingId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<List<MappingResponse>> GetMappingsByEmployeeAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[GetMappingsByEmployee] Fetching mappings for EmployeeId: {EmployeeId}, CompanyId: {CompanyId}",
                    employeeId, companyId);

                var employee = await _employeeService.GetByIdAsync(employeeId);
                if (employee == null || employee.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[GetMappingsByEmployee] Employee validation failed or access denied. EmployeeId: {EmployeeId}",
                        employeeId);
                    return new List<MappingResponse>();
                }

                var mappings = await _biometricRepo.GetMappingsByEmployeeAsync(employeeId);
                var responses = new List<MappingResponse>();

                foreach (var mapping in mappings)
                {
                    var device = await _biometricRepo.GetDeviceByIdAsync(mapping.DeviceId);
                    if (device?.CompanyId != companyId) continue;

                    responses.Add(new MappingResponse
                    {
                        MappingId = mapping.MappingId,
                        EmployeeId = mapping.EmployeeId,
                        EmployeeCode = employee?.EmployeeCode,
                        EmployeeName = employee?.FullName,
                        DeviceId = mapping.DeviceId,
                        DeviceCode = device?.DeviceCode,
                        DeviceName = device?.DeviceName,
                        PayCode = mapping.PayCode,
                        IsEnrolled = mapping.IsEnrolled,
                        EnrollmentDate = mapping.EnrollmentDate,
                        EnrollmentType = mapping.EnrollmentType,
                        IsActive = mapping.IsActive
                    });
                }

                _logger.LogInformation(
                    "[GetMappingsByEmployee] Found {MappingCount} mappings for EmployeeId: {EmployeeId}",
                    responses.Count, employeeId);

                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetMappingsByEmployee] ERROR fetching mappings. " +
                    "EmployeeId: {EmployeeId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    employeeId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<List<MappingResponse>> GetMappingsByDeviceAsync(int deviceId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[GetMappingsByDevice] Fetching mappings for DeviceId: {DeviceId}, CompanyId: {CompanyId}",
                    deviceId, companyId);

                var device = await _biometricRepo.GetDeviceByIdAsync(deviceId);
                if (device == null || device.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[GetMappingsByDevice] Device validation failed or access denied. DeviceId: {DeviceId}",
                        deviceId);
                    return new List<MappingResponse>();
                }

                var mappings = await _biometricRepo.GetMappingsByDeviceAsync(deviceId);
                var responses = new List<MappingResponse>();

                foreach (var mapping in mappings)
                {
                    var employee = await _employeeService.GetByIdAsync(mapping.EmployeeId);
                    if (employee?.CompanyId != companyId) continue;

                    responses.Add(new MappingResponse
                    {
                        MappingId = mapping.MappingId,
                        EmployeeId = mapping.EmployeeId,
                        EmployeeCode = employee?.EmployeeCode,
                        EmployeeName = employee?.FullName,
                        DeviceId = mapping.DeviceId,
                        DeviceCode = device?.DeviceCode,
                        DeviceName = device?.DeviceName,
                        PayCode = mapping.PayCode,
                        IsEnrolled = mapping.IsEnrolled,
                        EnrollmentDate = mapping.EnrollmentDate,
                        EnrollmentType = mapping.EnrollmentType,
                        IsActive = mapping.IsActive
                    });
                }

                _logger.LogInformation(
                    "[GetMappingsByDevice] Found {MappingCount} mappings for DeviceId: {DeviceId}",
                    responses.Count, deviceId);

                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetMappingsByDevice] ERROR fetching mappings. " +
                    "DeviceId: {DeviceId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<bool> UpdateMappingAsync(int mappingId, CreateMappingRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[UpdateMapping] Updating mapping: MappingId: {MappingId}, CompanyId: {CompanyId}",
                    mappingId, companyId);

                var mapping = await _biometricRepo.GetMappingByIdAsync(mappingId);
                if (mapping == null)
                {
                    _logger.LogWarning(
                        "[UpdateMapping] Mapping not found: MappingId: {MappingId}",
                        mappingId);
                    return false;
                }

                // Validate device and employee belong to company
                var device = await _biometricRepo.GetDeviceByIdAsync(mapping.DeviceId);
                var employee = await _employeeService.GetByIdAsync(mapping.EmployeeId);

                if (device?.CompanyId != companyId || employee?.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[UpdateMapping] Access denied. MappingId: {MappingId}, CompanyId: {CompanyId}",
                        mappingId, companyId);
                    return false;
                }

                mapping.PayCode = request.PayCode;
                mapping.IsEnrolled = request.IsEnrolled;
                mapping.EnrollmentType = request.EnrollmentType;
                mapping.FingerIndex = request.FingerIndex;
                mapping.Notes = request.Notes;

                var result = await _biometricRepo.UpdateMappingAsync(mapping);

                _logger.LogInformation(
                    "[UpdateMapping] Mapping updated. MappingId: {MappingId}, Success: {Success}",
                    mappingId, result);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[UpdateMapping] ERROR updating mapping. " +
                    "MappingId: {MappingId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    mappingId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<bool> DeleteMappingAsync(int mappingId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[DeleteMapping] Deleting mapping: MappingId: {MappingId}, CompanyId: {CompanyId}",
                    mappingId, companyId);

                var mapping = await _biometricRepo.GetMappingByIdAsync(mappingId);
                if (mapping == null)
                {
                    _logger.LogWarning(
                        "[DeleteMapping] Mapping not found: MappingId: {MappingId}",
                        mappingId);
                    return false;
                }

                var device = await _biometricRepo.GetDeviceByIdAsync(mapping.DeviceId);
                if (device?.CompanyId != companyId)
                {
                    _logger.LogWarning(
                        "[DeleteMapping] Access denied. MappingId: {MappingId}, CompanyId: {CompanyId}",
                        mappingId, companyId);
                    return false;
                }

                var result = await _biometricRepo.DeleteMappingAsync(mappingId);

                _logger.LogInformation(
                    "[DeleteMapping] Mapping deleted. MappingId: {MappingId}, Success: {Success}",
                    mappingId, result);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[DeleteMapping] ERROR deleting mapping. " +
                    "MappingId: {MappingId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    mappingId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        // ==================== RAW LOG MANAGEMENT ====================

        public async Task<List<RawLogResponse>> GetUnprocessedLogsAsync(int? deviceId, int limit)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[GetUnprocessedLogs] Fetching unprocessed logs. " +
                    "CompanyId: {CompanyId}, DeviceId: {DeviceId}, Limit: {Limit}",
                    companyId, deviceId, limit);

                var logs = await _biometricRepo.GetUnprocessedLogsAsync(companyId, deviceId, limit);
                var responses = new List<RawLogResponse>();

                foreach (var log in logs)
                {
                    var device = await _biometricRepo.GetDeviceByIdAsync(log.DeviceId);

                    responses.Add(new RawLogResponse
                    {
                        RawLogId = log.RawLogId,
                        DeviceCode = device?.DeviceCode,
                        DeviceName = device?.DeviceName,
                        PayCode = log.PayCode,
                        PunchDateTime = log.PunchDateTime,
                        PunchType = log.PunchType,
                        VerificationMode = log.VerificationMode,
                        IsProcessed = log.IsProcessed,
                        ProcessedAttendanceId = log.ProcessedAttendanceId,
                        ReceivedDateTime = log.ReceivedDateTime,
                        ErrorMessage = log.ErrorMessage,
                        ProcessedDateTime = log.ProcessedDateTime
                    });
                }

                _logger.LogInformation(
                    "[GetUnprocessedLogs] Found {LogCount} unprocessed logs",
                    responses.Count);

                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetUnprocessedLogs] ERROR fetching unprocessed logs. " +
                    "DeviceId: {DeviceId}, Limit: {Limit}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceId, limit, ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<int> GetUnprocessedCountAsync(int? deviceId = null)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[GetUnprocessedCount] Fetching count. CompanyId: {CompanyId}, DeviceId: {DeviceId}",
                    companyId, deviceId);

                var count = await _biometricRepo.GetUnprocessedCountAsync(companyId, deviceId);

                _logger.LogInformation(
                    "[GetUnprocessedCount] Unprocessed count: {Count}",
                    count);

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetUnprocessedCount] ERROR fetching count. " +
                    "DeviceId: {DeviceId}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceId, ex.Message, ex.StackTrace);
                throw;
            }
        }

        // ==================== SYNC OPERATIONS ====================

        public async Task<SyncResponse> ManualSyncDeviceAsync(
            string deviceCode,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var response = new SyncResponse
            {
                Errors = new List<AttendanceProcessError>(),
                SyncDateTime = DateTime.Now
            };

            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation(
                    "[ManualSync] Starting manual sync. " +
                    "DeviceCode: {DeviceCode}, CompanyId: {CompanyId}, FromDate: {FromDate}, ToDate: {ToDate}",
                    deviceCode, companyId, fromDate, toDate);

                var device = await _biometricRepo.GetDeviceByCodeAsync(deviceCode, companyId);
                if (device == null)
                {
                    _logger.LogWarning(
                        "[ManualSync] Device not found: {DeviceCode}",
                        deviceCode);

                    response.Success = false;
                    response.Message = "Device not found";
                    return response;
                }

                // Note: Actual device communication would go here
                // For now, returning placeholder
                response.Success = true;
                response.Message = "Manual sync completed. Implement device SDK for actual sync.";
                response.TotalLogsRetrieved = 0;
                response.ProcessedCount = 0;
                response.FailedCount = 0;

                _logger.LogInformation(
                    "[ManualSync] Manual sync completed. DeviceCode: {DeviceCode}",
                    deviceCode);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[ManualSync] ERROR during manual sync. " +
                    "DeviceCode: {DeviceCode}. Error: {ErrorMessage}, StackTrace: {StackTrace}",
                    deviceCode, ex.Message, ex.StackTrace);

                response.Success = false;
                response.Message = $"Error: {ex.Message}";
                return response;
            }
        }

        // ==================== HELPER METHODS ====================

        private int GetCurrentCompanyId()
        {
            try
            {
                var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
                if (!companyId.HasValue)
                {
                    _logger.LogError("[GetCurrentCompanyId] Company context missing from token");
                    throw new UnauthorizedAccessException("Company context missing");
                }

                _logger.LogDebug("[GetCurrentCompanyId] CompanyId retrieved: {CompanyId}", companyId.Value);
                return companyId.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetCurrentCompanyId] ERROR retrieving company ID. Error: {ErrorMessage}",
                    ex.Message);
                throw;
            }
        }

        private int GetCurrentUserId()
        {
            try
            {
                var userIdClaim = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    _logger.LogError("[GetCurrentUserId] User ID not found in token or invalid");
                    throw new UnauthorizedAccessException("User ID not found in token or invalid.");
                }

                _logger.LogDebug("[GetCurrentUserId] UserId retrieved: {UserId}", userId);
                return userId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetCurrentUserId] ERROR retrieving user ID. Error: {ErrorMessage}",
                    ex.Message);
                throw;
            }
        }
    }
}
