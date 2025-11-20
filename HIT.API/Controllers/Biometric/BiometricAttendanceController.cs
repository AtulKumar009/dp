using HIT.BLL.Interfaces.Biometric;
using HIT.Common.DTOs.Biometric;
using HIT.Common.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Biometric
{
    [Route("api/[controller]")]
    [ApiController]
    public class BiometricAttendanceController : ControllerBase
    {
        private readonly IBiometricAttendanceService _biometricService;
        private readonly ILogger<BiometricAttendanceController> _logger;

        public BiometricAttendanceController(
            IBiometricAttendanceService biometricService,
            ILogger<BiometricAttendanceController> logger)
        {
            _biometricService = biometricService;
            _logger = logger;
        }

        // ==================== WEBHOOK ENDPOINT ====================

        /// <summary>
        /// Webhook for devices to push attendance in real-time
        /// URL: POST /api/BiometricAttendance/device-push
        /// </summary>
        [HttpPost("device-push")]
        [AllowAnonymous]
        public async Task<IActionResult> ReceiveDevicePush([FromBody] DeviceAttendanceRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "[ReceiveDevicePush] Received device push. DeviceCode: {DeviceCode}, PayCode: {PayCode}",
                    request?.DeviceCode, request?.PayCode);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("[ReceiveDevicePush] Invalid model state");
                    return BadRequest(new
                    {
                        statusCode = 400,
                        success = false,
                        message = "Invalid request data",
                        errors = ModelState
                    });
                }

                var result = await _biometricService.ProcessDeviceAttendanceAsync(request);

                if (result.Success)
                {
                    _logger.LogInformation(
                        "[ReceiveDevicePush] Successfully processed. ProcessedCount: {ProcessedCount}",
                        result.ProcessedCount);

                    return Ok(new
                    {
                        statusCode = 200,
                        success = true,
                        message = result.Message,
                        data = new
                        {
                            processedCount = result.ProcessedCount,
                            failedCount = result.FailedCount
                        }
                    });
                }
                else
                {
                    _logger.LogWarning(
                        "[ReceiveDevicePush] Processing failed. Message: {Message}",
                        result.Message);

                    return BadRequest(new
                    {
                        statusCode = 400,
                        success = false,
                        message = result.Message,
                        errors = result.Errors
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[ReceiveDevicePush] ERROR. DeviceCode: {DeviceCode}, PayCode: {PayCode}. Error: {ErrorMessage}",
                    request?.DeviceCode, request?.PayCode, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Internal server error while processing attendance",
                    error = ex.Message
                });
            }
        }
        /// <summary>
        /// Bulk map employees from Excel
        /// </summary>
        /// <param name="request">Excel file (.xlsx)</param>
        /// <returns></returns>
        [HttpPost("bulk-map-import")]
        [Authorize]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> BulkMapImport([FromForm] BulkMapImportRequest request)
        {
            try
            {
                _logger.LogInformation("[BulkMapImport] Starting bulk mapping import");

                var file = request.File;

                if (file == null || file.Length == 0)
                {
                    return BadRequest(new
                    {
                        statusCode = 400,
                        success = false,
                        message = "No file uploaded"
                    });
                }

                using var stream = file.OpenReadStream();
                var mappings = ExcelHelper.ImportFromExcel<BulkMappingImportDto>(stream);

                int successCount = 0;
                int failCount = 0;

                foreach (var item in mappings)
                {
                    try
                    {
                        var device = await _biometricService.GetDeviceByCodeAsync(item.DeviceCode);
                        if (device == null)
                        {
                            failCount++;
                            continue;
                        }

                        var mapping = new CreateMappingRequest
                        {
                            EmployeeId = item.EmployeeId,
                            DeviceId = device.DeviceId,
                            PayCode = item.PayCode,
                            IsEnrolled = true,
                            EnrollmentType = item.EnrollmentType ?? "Fingerprint"
                        };

                        await _biometricService.CreateMappingAsync(mapping);
                        successCount++;
                    }
                    catch
                    {
                        failCount++;
                    }
                }

                _logger.LogInformation(
                    "[BulkMapImport] Import completed. Success: {SuccessCount}, Failed: {FailCount}",
                    successCount, failCount);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = $"Import completed: {successCount} success, {failCount} failed",
                    data = new
                    {
                        successCount,
                        failCount
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[BulkMapImport] ERROR. Error: {ErrorMessage}", ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Bulk import failed",
                    error = ex.Message
                });
            }
        }


        // ==================== DEVICE MANAGEMENT ====================

        /// <summary>
        /// Register a new biometric device
        /// POST /api/BiometricAttendance/register-device
        /// </summary>
        [HttpPost("register-device")]
        
        public async Task<IActionResult> RegisterDevice([FromBody] RegisterDeviceRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "[RegisterDevice] Registering device. DeviceCode: {DeviceCode}, DeviceName: {DeviceName}",
                    request?.DeviceCode, request?.DeviceName);

                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        statusCode = 400,
                        success = false,
                        message = "Invalid request data",
                        errors = ModelState
                    });
                }

                var deviceId = await _biometricService.CreateDeviceAsync(request);

                _logger.LogInformation(
                    "[RegisterDevice] Device registered. DeviceId: {DeviceId}",
                    deviceId);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Device registered successfully",
                    data = new { deviceId }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[RegisterDevice] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[RegisterDevice] ERROR. DeviceCode: {DeviceCode}. Error: {ErrorMessage}",
                    request?.DeviceCode, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Device registration failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get all devices for company
        /// GET /api/BiometricAttendance/devices
        /// </summary>
        [HttpGet("devices")]
        public async Task<IActionResult> GetAllDevices([FromQuery] bool? isActive = null)
        {
            try
            {
                _logger.LogInformation("[GetAllDevices] Fetching devices. IsActive: {IsActive}", isActive);

                var devices = await _biometricService.GetAllDevicesAsync(isActive);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Devices retrieved successfully",
                    data = devices,
                    count = devices.Count
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[GetAllDevices] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[GetAllDevices] ERROR. Error: {ErrorMessage}", ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Error fetching devices",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get device by code
        /// GET /api/BiometricAttendance/device/{deviceCode}
        /// </summary>
        [HttpGet("device/{deviceCode}")]
        public async Task<IActionResult> GetDeviceByCode(string deviceCode)
        {
            try
            {
                _logger.LogInformation("[GetDeviceByCode] Fetching device: {DeviceCode}", deviceCode);

                var device = await _biometricService.GetDeviceByCodeAsync(deviceCode);

                if (device == null)
                {
                    _logger.LogWarning("[GetDeviceByCode] Device not found: {DeviceCode}", deviceCode);
                    return NotFound(new
                    {
                        statusCode = 404,
                        success = false,
                        message = "Device not found"
                    });
                }

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Device retrieved successfully",
                    data = device
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[GetDeviceByCode] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetDeviceByCode] ERROR. DeviceCode: {DeviceCode}. Error: {ErrorMessage}",
                    deviceCode, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Error fetching device",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Test device connection
        /// POST /api/BiometricAttendance/test-device/{deviceCode}
        /// </summary>
        [HttpPost("test-device/{deviceCode}")]
        public async Task<IActionResult> TestDevice(string deviceCode)
        {
            try
            {
                _logger.LogInformation("[TestDevice] Testing device: {DeviceCode}", deviceCode);

                var result = await _biometricService.TestDeviceConnectionAsync(deviceCode);

                return Ok(new
                {
                    statusCode = 200,
                    success = result.Success,
                    message = result.Message,
                    data = new
                    {
                        deviceName = result.DeviceName,
                        ipAddress = result.IpAddress,
                        port = result.Port,
                        connectionType = result.ConnectionType
                    }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[TestDevice] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[TestDevice] ERROR. DeviceCode: {DeviceCode}. Error: {ErrorMessage}",
                    deviceCode, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Device test failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Update device
        /// PUT /api/BiometricAttendance/device/{deviceId}
        /// </summary>
        [HttpPut("device/{deviceId}")]
        public async Task<IActionResult> UpdateDevice(int deviceId, [FromBody] RegisterDeviceRequest request)
        {
            try
            {
                _logger.LogInformation("[UpdateDevice] Updating device: DeviceId: {DeviceId}", deviceId);

                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        statusCode = 400,
                        success = false,
                        message = "Invalid request data",
                        errors = ModelState
                    });
                }

                var success = await _biometricService.UpdateDeviceAsync(deviceId, request);

                if (!success)
                {
                    _logger.LogWarning("[UpdateDevice] Device not found: DeviceId: {DeviceId}", deviceId);
                    return NotFound(new
                    {
                        statusCode = 404,
                        success = false,
                        message = "Device not found or access denied"
                    });
                }

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Device updated successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[UpdateDevice] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[UpdateDevice] ERROR. DeviceId: {DeviceId}. Error: {ErrorMessage}",
                    deviceId, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Device update failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Delete device
        /// DELETE /api/BiometricAttendance/device/{deviceId}
        /// </summary>
        [HttpDelete("device/{deviceId}")]
        
        public async Task<IActionResult> DeleteDevice(int deviceId)
        {
            try
            {
                _logger.LogInformation("[DeleteDevice] Deleting device: DeviceId: {DeviceId}", deviceId);

                var success = await _biometricService.DeleteDeviceAsync(deviceId);

                if (!success)
                {
                    _logger.LogWarning("[DeleteDevice] Device not found: DeviceId: {DeviceId}", deviceId);
                    return NotFound(new
                    {
                        statusCode = 404,
                        success = false,
                        message = "Device not found or access denied"
                    });
                }

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Device deleted successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[DeleteDevice] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[DeleteDevice] ERROR. DeviceId: {DeviceId}. Error: {ErrorMessage}",
                    deviceId, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Device deletion failed",
                    error = ex.Message
                });
            }
        }

        // ==================== EMPLOYEE MAPPING ====================

        /// <summary>
        /// Map employee to device with PayCode
        /// POST /api/BiometricAttendance/map-employee
        /// </summary>
        [HttpPost("map-employee")]
        
        public async Task<IActionResult> MapEmployee([FromBody] CreateMappingRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "[MapEmployee] Creating mapping. EmployeeId: {EmployeeId}, DeviceId: {DeviceId}, PayCode: {PayCode}",
                    request?.EmployeeId, request?.DeviceId, request?.PayCode);

                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        statusCode = 400,
                        success = false,
                        message = "Invalid request data",
                        errors = ModelState
                    });
                }

                var mappingId = await _biometricService.CreateMappingAsync(request);

                _logger.LogInformation("[MapEmployee] Mapping created. MappingId: {MappingId}", mappingId);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Employee mapped successfully",
                    data = new { mappingId }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[MapEmployee] Unauthorized or validation failed");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[MapEmployee] ERROR. EmployeeId: {EmployeeId}, DeviceId: {DeviceId}. Error: {ErrorMessage}",
                    request?.EmployeeId, request?.DeviceId, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Mapping failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get all mappings for an employee
        /// GET /api/BiometricAttendance/employee-mappings/{employeeId}
        /// </summary>
        [HttpGet("employee-mappings/{employeeId}")]
        
        public async Task<IActionResult> GetEmployeeMappings(int employeeId)
        {
            try
            {
                _logger.LogInformation("[GetEmployeeMappings] Fetching mappings for EmployeeId: {EmployeeId}", employeeId);

                var mappings = await _biometricService.GetMappingsByEmployeeAsync(employeeId);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Employee mappings retrieved successfully",
                    data = mappings,
                    count = mappings.Count
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[GetEmployeeMappings] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetEmployeeMappings] ERROR. EmployeeId: {EmployeeId}. Error: {ErrorMessage}",
                    employeeId, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Error fetching employee mappings",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get all mappings for a device
        /// GET /api/BiometricAttendance/device-mappings/{deviceId}
        /// </summary>
        [HttpGet("device-mappings/{deviceId}")]
        public async Task<IActionResult> GetDeviceMappings(int deviceId)
        {
            try
            {
                _logger.LogInformation("[GetDeviceMappings] Fetching mappings for DeviceId: {DeviceId}", deviceId);

                var mappings = await _biometricService.GetMappingsByDeviceAsync(deviceId);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Device mappings retrieved successfully",
                    data = mappings,
                    count = mappings.Count
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[GetDeviceMappings] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[GetDeviceMappings] ERROR. DeviceId: {DeviceId}. Error: {ErrorMessage}",
                    deviceId, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Error fetching device mappings",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Update employee mapping
        /// PUT /api/BiometricAttendance/mapping/{mappingId}
        /// </summary>
        [HttpPut("mapping/{mappingId}")]
        public async Task<IActionResult> UpdateMapping(int mappingId, [FromBody] CreateMappingRequest request)
        {
            try
            {
                _logger.LogInformation("[UpdateMapping] Updating mapping: MappingId: {MappingId}", mappingId);

                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        statusCode = 400,
                        success = false,
                        message = "Invalid request data",
                        errors = ModelState
                    });
                }

                var success = await _biometricService.UpdateMappingAsync(mappingId, request);

                if (!success)
                {
                    _logger.LogWarning("[UpdateMapping] Mapping not found: MappingId: {MappingId}", mappingId);
                    return NotFound(new
                    {
                        statusCode = 404,
                        success = false,
                        message = "Mapping not found or access denied"
                    });
                }

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Mapping updated successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[UpdateMapping] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[UpdateMapping] ERROR. MappingId: {MappingId}. Error: {ErrorMessage}",
                    mappingId, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Mapping update failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Delete employee mapping
        /// DELETE /api/BiometricAttendance/mapping/{mappingId}
        /// </summary>
        [HttpDelete("mapping/{mappingId}")]
        public async Task<IActionResult> DeleteMapping(int mappingId)
        {
            try
            {
                _logger.LogInformation("[DeleteMapping] Deleting mapping: MappingId: {MappingId}", mappingId);

                var success = await _biometricService.DeleteMappingAsync(mappingId);

                if (!success)
                {
                    _logger.LogWarning("[DeleteMapping] Mapping not found: MappingId: {MappingId}", mappingId);
                    return NotFound(new
                    {
                        statusCode = 404,
                        success = false,
                        message = "Mapping not found or access denied"
                    });
                }

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Mapping deleted successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[DeleteMapping] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[DeleteMapping] ERROR. MappingId: {MappingId}. Error: {ErrorMessage}",
                    mappingId, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Mapping deletion failed",
                    error = ex.Message
                });
            }
        }

   

        // ==================== MONITORING & TROUBLESHOOTING ====================

        /// <summary>
        /// Get unprocessed raw logs
        /// GET /api/BiometricAttendance/raw-logs/unprocessed
        /// </summary>
        [HttpGet("raw-logs/unprocessed")]
       
        public async Task<IActionResult> GetUnprocessedLogs(
            [FromQuery] int? deviceId = null,
            [FromQuery] int limit = 100)
        {
            try
            {
                _logger.LogInformation(
                    "[GetUnprocessedLogs] Fetching unprocessed logs. DeviceId: {DeviceId}, Limit: {Limit}",
                    deviceId, limit);

                var logs = await _biometricService.GetUnprocessedLogsAsync(deviceId, limit);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Unprocessed logs retrieved successfully",
                    data = logs,
                    count = logs.Count
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[GetUnprocessedLogs] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[GetUnprocessedLogs] ERROR. Error: {ErrorMessage}", ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Error fetching unprocessed logs",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get unprocessed count
        /// GET /api/BiometricAttendance/unprocessed-count
        /// </summary>
        [HttpGet("unprocessed-count")]
    
        public async Task<IActionResult> GetUnprocessedCount([FromQuery] int? deviceId = null)
        {
            try
            {
                _logger.LogInformation(
                    "[GetUnprocessedCount] Fetching count. DeviceId: {DeviceId}",
                    deviceId);

                var count = await _biometricService.GetUnprocessedCountAsync(deviceId);

                return Ok(new
                {
                    statusCode = 200,
                    success = true,
                    message = "Count retrieved successfully",
                    data = new { count }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[GetUnprocessedCount] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[GetUnprocessedCount] ERROR. Error: {ErrorMessage}", ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Error fetching count",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Retry failed logs
        /// POST /api/BiometricAttendance/retry-failed
        /// </summary>
        [HttpPost("retry-failed")]
      
        public async Task<IActionResult> RetryFailedLogs(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                _logger.LogInformation(
                    "[RetryFailedLogs] Starting retry. FromDate: {FromDate}, ToDate: {ToDate}",
                    fromDate, toDate);

                var result = await _biometricService.RetryFailedLogsAsync(fromDate, toDate);

                return Ok(new
                {
                    statusCode = 200,
                    success = result.Success,
                    message = result.Message,
                    data = new
                    {
                        processedCount = result.ProcessedCount,
                        failedCount = result.FailedCount,
                        errors = result.Errors
                    }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[RetryFailedLogs] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[RetryFailedLogs] ERROR. Error: {ErrorMessage}", ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Retry failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Manual sync - Pull data from device
        /// POST /api/BiometricAttendance/manual-sync/{deviceCode}
        /// </summary>
        [HttpPost("manual-sync/{deviceCode}")]
        
        public async Task<IActionResult> ManualSync(
            string deviceCode,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                _logger.LogInformation(
                    "[ManualSync] Starting manual sync. DeviceCode: {DeviceCode}, FromDate: {FromDate}, ToDate: {ToDate}",
                    deviceCode, fromDate, toDate);

                var result = await _biometricService.ManualSyncDeviceAsync(deviceCode, fromDate, toDate);

                return Ok(new
                {
                    statusCode = 200,
                    success = result.Success,
                    message = result.Message,
                    data = new
                    {
                        totalLogsRetrieved = result.TotalLogsRetrieved,
                        processedCount = result.ProcessedCount,
                        failedCount = result.FailedCount,
                        syncDateTime = result.SyncDateTime,
                        errors = result.Errors
                    }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "[ManualSync] Unauthorized");
                return Unauthorized(new
                {
                    statusCode = 401,
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[ManualSync] ERROR. DeviceCode: {DeviceCode}. Error: {ErrorMessage}",
                    deviceCode, ex.Message);

                return StatusCode(500, new
                {
                    statusCode = 500,
                    success = false,
                    message = "Manual sync failed",
                    error = ex.Message
                });
            }
        }
    }

    // DTO for bulk mapping import
    public class BulkMappingImportDto
    {
        public int EmployeeId { get; set; }
        public string DeviceCode { get; set; }
        public string PayCode { get; set; }
        public string EnrollmentType { get; set; }
    }
}
