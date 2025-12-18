using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Attendance;
using HIT.BLL.Interfaces.Location;
using HIT.BLL.Interfaces.PunchType;
using HIT.BLL.Interfaces.ShiftMapping;
using HIT.BLL.Mappers;
using HIT.BLL.Services.AttendanceCalculation;
using HIT.Common.DTOs.Attendance;
using HIT.Common.DTOs.AttendanceCalculation;
using HIT.Common.DTOs.Location;
using HIT.Common.Exceptions;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Attendance
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IPunchTypeService _punchTypeService;
        private readonly IEmployeeService _employeeService;
        private readonly IShiftService _shiftService;
        private readonly IEmployeeShiftMappingService _employeeShiftMappingService;
        private readonly ILocationService _locationService;
        private readonly ILogger<AttendanceService> _logger;
        private readonly IEmployeeOTPermissionRepository _employeeOTPermissionRepository;




        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            ITokenHelper tokenHelper,
                IPunchTypeService punchTypeService,
                 IEmployeeService employeeService,
                 IEmployeeShiftMappingService employeeShiftMappingService,
                 ILogger<AttendanceService> logger,
                 IEmployeeOTPermissionRepository employeeOTPermissionRepository,
        IShiftService shiftService,
        ILocationService locationService,
            IHttpContextAccessor httpContextAccessor)
        {
            _attendanceRepository = attendanceRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _employeeService = employeeService;
            _shiftService = shiftService;
            _logger = logger;
            _punchTypeService = punchTypeService;
            _employeeShiftMappingService = employeeShiftMappingService;
            _locationService = locationService;
            _employeeOTPermissionRepository = employeeOTPermissionRepository;
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }
        public async Task<List<MonthlyAttendanceSummary>> GetAllMonthlyAttendanceSummariesAsync()
        {
            int companyId = GetCurrentCompanyId();


            try
            {
                var summaries = await _attendanceRepository.GetAllMonthlyAttendanceSummariesAsync(companyId);

                if (summaries == null || !summaries.Any())
                    throw new UserFriendlyException(404, "No monthly attendance summaries found for the given company.");

                return summaries;
            }
            catch (UserFriendlyException)
            {
                // Pass through known validation/friendly exceptions
                throw;
            }
            catch (Exception ex)
            {
                // Wrap unexpected exceptions with a clear message
                throw new UserFriendlyException(500, $"Failed to retrieve monthly attendance summaries. Details: {ex.Message}");
            }
        }

        public async Task<AttendanceResponse> CreateAttendanceAsync(
        CreateAttendanceRequest request,
        double? latitude,
        double? longitude,
        double? accuracyMeters = null,
        string? source = null,
        string? address = null,
        string? city = null,
        string? state = null,
        string? country = null,
        string? postalCode = null,
        string? locationType = null,
        string? deviceInfo = null,
        string? ipAddress = null,
        DateTime? capturedAt = null,
        string? remarks = null)
        {

            int companyId = GetCurrentCompanyId();

            if (request == null)
                throw new UserFriendlyException(400, "Request payload cannot be null.");

            if (request.EmployeeId <= 0)
                throw new UserFriendlyException(400, "Invalid EmployeeId.");

            if (request.AttendanceDate == default)
                throw new UserFriendlyException(400, "AttendanceDate is required.");
            if (string.IsNullOrWhiteSpace(request.Status))
                throw new UserFriendlyException(400, "Attendance Status is required.");

            if (string.IsNullOrWhiteSpace(request.PunchTypeCode))
                throw new UserFriendlyException(400, "PunchTypeCode is required.");
          
            // Fetch all attendance records for employee for that date
            var existingAttendance = await _attendanceRepository.GetAttendancesByEmployeeIdAndDateAsync(
       request.EmployeeId,
       request.AttendanceDate.Date,
       companyId
   );

            // Only check if the punch type being submitted already exists
            bool punchAlreadyMarked = existingAttendance.Any(a =>
                string.Equals(a.PunchType, request.PunchTypeCode, StringComparison.OrdinalIgnoreCase)
            );

            if (punchAlreadyMarked)
            {
                throw new UserFriendlyException(
                    409,
                    $"Attendance already exists for '{request.PunchTypeCode}' today."
                );
            }


            try
            {

                // Can employee punch?
                bool canMark = await CanEmployeeMarkAttendanceAsync(
                    request.EmployeeId,
                    request.AttendanceDate,
                    request.InTime
                );

                if (!canMark)
                    throw new UserFriendlyException(400, "Employee cannot mark attendance outside assigned shift.");

                // Validate Punch Type
                var punchTypes = await _punchTypeService.GetAllPunchTypes();
                var punchType = punchTypes.FirstOrDefault(pt =>
                    pt.Code.Equals(request.PunchTypeCode, StringComparison.OrdinalIgnoreCase));

                if (punchType == null)
                    throw new UserFriendlyException(400, $"Invalid PunchType: {request.PunchTypeCode}");

                var model = request.ToEmployeeAttendance();

                // Set IN/OUT timestamps properly
                if (request.InTime.HasValue)
                    model.InTime = request.AttendanceDate.Date + request.InTime.Value.TimeOfDay;

                if (request.OutTime.HasValue)
                    model.OutTime = request.AttendanceDate.Date + request.OutTime.Value.TimeOfDay;

                // Validate logical timestamps
                if (model.InTime.HasValue && model.OutTime.HasValue && model.OutTime < model.InTime)
                    throw new UserFriendlyException(400, "OutTime cannot be earlier than InTime.");

                // Calculate working hours
                if (model.InTime.HasValue && model.OutTime.HasValue)
                    model.TotalHours = (model.OutTime.Value - model.InTime.Value).TotalHours;

                model.Latitude = latitude;
                model.Longitude = longitude;
                model.CompanyId = companyId;
                model.PunchType = punchType.Code;
                model.DeviceId = request.DeviceId;
                model.VerificationMode = request.VerificationMode;
                model.IsManual = request.IsManual ?? false;

                var employee = await _employeeService.GetByIdAsync(request.EmployeeId);

                if (employee == null)
                    throw new UserFriendlyException(404, "Employee not found.");

                var attendanceId = await _attendanceRepository.CreateAttendanceAsync(model);
                var saved = await _attendanceRepository.GetAttendanceByIdAsync(attendanceId, companyId);

                if (saved == null)
                    throw new UserFriendlyException(500, "Failed to retrieve created attendance.");

                // Save geo location if any
                if (latitude.HasValue && longitude.HasValue)
                {
                    try
                    {
                        var locationRequest = new LocationModelRequest
                        {
                            Latitude = latitude.Value,
                            Longitude = longitude.Value,
                            AccuracyMeters = accuracyMeters,
                            Source = source,
                            Address = address,
                            City = city,
                            State = state,
                            Country = country,
                            PostalCode = postalCode,
                            LocationType = locationType,
                            DeviceInfo = deviceInfo,
                            IPAddress = ipAddress,
                            CapturedAt = capturedAt ?? DateTime.UtcNow,
                            Remarks = remarks
                        };

                        await _locationService.CreateLocationAsync(
                            locationRequest,
                            userIdFromRequest: request.EmployeeId,
                            userNameFromRequest: employee.FullName
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Location save failed but attendance saved.");
                    }
                }

                return saved.ToAttendanceResponse();
            }
            catch (UserFriendlyException)
            {
                // Re-throw with the exact message set above
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating attendance for EmployeeId={Id}", request.EmployeeId);
                throw new UserFriendlyException(500, $"Unexpected error: {ex.Message}");
            }
        }
        public async Task<MonthlyAttendanceSummaryResponse> SaveMonthlySummaryAsync(MonthlyAttendanceSummaryRequest request)
        {
            if (request == null)
                throw new UserFriendlyException(400, "Request cannot be null.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            // Use one consistent timestamp
            var now = DateTime.Now;

            // Map Request DTO → DAL Model
            var model = new MonthlyAttendanceSummary
            {
                EmployeeId = request.EmployeeId,
                TotalMonthDays = request.TotalMonthDays,
                PresentDays = request.PresentDays,
                LeaveDays = request.LeaveDays,
                AbsentDays = request.AbsentDays,
                Month=request.Month,
                Year=request.Year,
                OTHours = request.OTHours,
                CompanyId = companyId,
                CreatedAt = now,
                CreatedBy = userId,
                UpdatedAt = null,
                UpdatedBy = null
            };

            // Save to DB
            var summaryId = await _attendanceRepository.SaveMonthlyAttendanceSummaryAsync(model, companyId);

            // Prepare Response
            return new MonthlyAttendanceSummaryResponse
            {
                SummaryId = summaryId,
                EmployeeId = model.EmployeeId,
                TotalMonthDays = model.TotalMonthDays,
                PresentDays = model.PresentDays,
                Month = model.Month,
                Year = model.Year,
                LeaveDays = model.LeaveDays,
                AbsentDays = model.AbsentDays,
                OTHours = model.OTHours,
                CreatedAt = model.CreatedAt,
                CreatedBy = userId,
                CompanyId = companyId
            };
        }

        public async Task<bool> UpdateAttendanceAsync(UpdateAttendanceRequest request, double? latitude, double? longitude)
        {
            int companyId = GetCurrentCompanyId();

            if (request.AttendanceId <= 0)
                throw new ArgumentException("Invalid attendance ID.");

            if (request.InTime.HasValue && request.OutTime.HasValue && request.InTime > request.OutTime)
                throw new ArgumentException("InTime cannot be after OutTime.");

            var model = request.ToEmployeeAttendance();

            if (request.InTime.HasValue)
                model.InTime = request.AttendanceDate.Date + request.InTime.Value.TimeOfDay;

            if (request.OutTime.HasValue)
                model.OutTime = request.AttendanceDate.Date + request.OutTime.Value.TimeOfDay;

            if (model.InTime.HasValue && model.OutTime.HasValue)
                model.TotalHours = (model.OutTime.Value - model.InTime.Value).TotalHours;

            model.Latitude = latitude;
            model.Longitude = longitude;
            model.CompanyId = companyId;

            return await _attendanceRepository.UpdateAttendanceAsync(model);
        }
        public async Task<int> GetPunchCountByEmployeeIdAndDateAsync(int employeeId, DateTime date)
        {
            int companyId = GetCurrentCompanyId();
            return await _attendanceRepository.GetPunchCountByEmployeeIdAndDateAsync(employeeId, date, companyId);
        }

        public async Task<bool> DeleteAttendanceAsync(int attendanceId)
        {
            int companyId = GetCurrentCompanyId();
            return await _attendanceRepository.DeleteAttendanceAsync(attendanceId, companyId);
        }


        public async Task<AttendanceResponse?> GetAttendanceByIdAsync(int attendanceId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var attendance = await _attendanceRepository.GetAttendanceByIdAsync(attendanceId, companyId);
                if (attendance == null)
                    return null;

                // Get location records as LocationModelResponse (assume your locationService returns this)
                var locations = await _locationService.GetLocationsByEmployeeIdAsync(attendance.EmployeeId);
                var locationResponse = locations?
                    .Where(loc => loc.CapturedAt.Date == attendance.AttendanceDate.Date)
                    .OrderBy(loc => Math.Abs((loc.CapturedAt - attendance.AttendanceDate).Ticks))
                    .FirstOrDefault();

                // Convert LocationModelResponse to LocationModel for your mapper
                var location = locationResponse?.ToLocationModel();

                return attendance.ToAttendanceResponse(location);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendanceByIdAsync] Error retrieving attendance with ID {attendanceId}: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<AttendanceResponse>> GetAllAttendancesAsync()
        {
            int companyId = GetCurrentCompanyId();
            var attendances = await _attendanceRepository.GetAllAttendancesAsync(companyId);

            // Optionally get all locations in bulk for efficiency
            var allLocations = await _locationService.GetAllLocationsAsync();

            var responses = attendances.Select(a =>
            {
                var locationResponse = allLocations
                    .Where(loc => loc.UserId == a.EmployeeId && loc.CapturedAt.Date == a.AttendanceDate.Date)
                    .OrderBy(loc => Math.Abs((loc.CapturedAt - a.AttendanceDate).Ticks))
                    .FirstOrDefault();

                return a.ToAttendanceResponse(locationResponse?.ToLocationModel());
            });

            return responses.ToList();
        }

        public async Task<IEnumerable<AttendanceResponse>> GetAttendancesByEmployeeIdAsync(int employeeId)
        {
            int companyId = GetCurrentCompanyId();
            try
            {
                // Fetch all attendance entries for employee
                var records = await _attendanceRepository.GetAllAttendecneByEmployeeId(employeeId, companyId);

                // Fetch all locations for employee (presumed to be LocationModelResponse)
                var locations = await _locationService.GetLocationsByEmployeeIdAsync(employeeId);

                // Combine: For each attendance record, map the closest/corresponding location
                return records.Select(att =>
                {
                    var location = locations
                        .Where(loc => loc.CapturedAt.Date == att.AttendanceDate.Date)
                        .OrderBy(loc => Math.Abs((loc.CapturedAt - att.AttendanceDate).Ticks))
                        .FirstOrDefault()
                        ?.ToLocationModel();
                    return att.ToAttendanceResponse(location);
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendancesByEmployeeIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<AttendanceResponse>> GetAttendancesByEmployeeIdAndDateAsync(int employeeId, DateTime dateTime)
        {
            int companyId = GetCurrentCompanyId();
            try
            {
                // Fetch attendance entries for employee and date
                var records = await _attendanceRepository.GetAttendancesByEmployeeIdAndDateAsync(employeeId, dateTime, companyId);

                // Fetch all locations for employee
                var locations = await _locationService.GetLocationsByEmployeeIdAsync(employeeId);

                // Match the most relevant location for each attendance record
                return records.Select(att =>
                {
                    var location = locations
                        .Where(loc => loc.CapturedAt.Date == att.AttendanceDate.Date)
                        .OrderBy(loc => Math.Abs((loc.CapturedAt - att.AttendanceDate).Ticks))
                        .FirstOrDefault()
                        ?.ToLocationModel();
                    return att.ToAttendanceResponse(location);
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendancesByEmployeeIdAndDateAsync] ERROR: {ex.Message}");
                throw;
            }
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
        public async Task<int> ImportAttendanceFromExcelAsync(Stream fileStream)
        {
            int companyId = GetCurrentCompanyId();
            int createdCount = 0;

            try
            {
                var importList = ExcelHelper.ImportFromExcel<EmployeeAttendanceImportDto>(fileStream);

                if (importList == null || !importList.Any())
                    throw new UserFriendlyException(400, "Excel file is empty or invalid.");

                var employees = await _employeeService.GetAllAsync();
                var shifts = await _shiftService.GetAllShiftAsync();

                foreach (var item in importList)
                {
                    try
                    {
                        var employee = employees.FirstOrDefault(e => e.EmployeeCode == item.EmployeeCode);

                        if (employee == null)
                        {
                            _logger.LogWarning("[Import] Employee not found: {Emp}", item.EmployeeCode);
                            continue;
                        }

                        var shift = shifts.FirstOrDefault(s => s.ShiftName == item.ShiftName);

                        // IN Punch
                        if (item.InTime != TimeSpan.Zero)
                        {
                            var inRequest = new CreateAttendanceRequest
                            {
                                EmployeeId = employee.Id,
                                AttendanceDate = item.AttendanceDate,
                                InTime = item.AttendanceDate.Date + item.InTime,
                                PunchTypeCode = "IN",
                                WorkType = item.WorkType,
                                Status = "Present",
                                ShiftId = shift?.Id
                            };

                            await CreateAttendanceAsync(inRequest, null, null);
                            createdCount++;
                        }

                        // OUT Punch
                        if (item.OutTime != TimeSpan.Zero)
                        {
                            var outRequest = new CreateAttendanceRequest
                            {
                                EmployeeId = employee.Id,
                                AttendanceDate = item.AttendanceDate,
                                OutTime = item.AttendanceDate.Date + item.OutTime,
                                PunchTypeCode = "OUT",
                                WorkType = item.WorkType,
                                Status = "Present",
                                ShiftId = shift?.Id
                            };

                            await CreateAttendanceAsync(outRequest, null, null);
                            createdCount++;
                        }
                    }
                    catch (UserFriendlyException ex)
                    {
                        _logger.LogWarning(ex, "[Import] Skipped row for Emp={EmpCode}", item.EmployeeCode);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[Import] Failed for Emp={EmpCode}", item.EmployeeCode);
                    }
                }

                return createdCount;
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import Attendance Excel failed.");
                throw new UserFriendlyException(500, "Failed to import attendance from Excel. Please check the file.");
            }
        }
        public async Task<byte[]> ExportAttendanceToExcelAsync()
        {
            int companyId = GetCurrentCompanyId();

            var attendances = await _attendanceRepository.GetAllAttendancesAsync(companyId);
            var employees = await _employeeService.GetAllAsync();
            var shifts = await _shiftService.GetAllShiftAsync();

            var grouped = attendances
                .GroupBy(a => new { a.EmployeeId, a.AttendanceDate.Date })
                .Select(g =>
                {
                    var employee = employees.FirstOrDefault(e => e.Id == g.Key.EmployeeId);
                    var shift = shifts.FirstOrDefault(s => s.Id == g.First().ShiftId);

                    var inPunch = g.FirstOrDefault(a => a.PunchType == "IN");
                    var outPunch = g.FirstOrDefault(a => a.PunchType == "OUT");

                    return new EmployeeAttendanceExportDto
                    {
                        EmployeeCode = employee?.EmployeeCode ?? "N/A",
                        FullName = employee?.FullName ?? "N/A",
                        AttendanceDate = g.Key.Date,
                        InTime = inPunch?.InTime?.TimeOfDay,
                        OutTime = outPunch?.OutTime?.TimeOfDay,
                        TotalHours = (inPunch?.InTime.HasValue == true && outPunch?.OutTime.HasValue == true)
                            ? (outPunch.OutTime.Value - inPunch.InTime.Value).TotalHours
                            : 0,
                        Status = inPunch?.Status ?? "Absent",
                        WorkType = inPunch?.WorkType,
                        ShiftName = shift?.ShiftName ?? "N/A",
                        Remarks = inPunch?.WorkType
                    };
                }).ToList();

            return ExcelHelper.ExportToExcel(grouped, "Attendance");
        }
        public async Task<MonthlySummaryImportResult> ImportMonthlySummaryFromExcelAsync(Stream fileStream)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();
            int processedCount = 0;

            var errors = new List<MonthlySummaryImportError>();

            try
            {
                var importList = ExcelHelper.ImportFromExcel<MonthlyAttendanceSummaryExcelDto>(fileStream);

                if (importList == null || !importList.Any())
                    throw new UserFriendlyException(400, "Excel file is empty or invalid.");

                // 🔹 Load employees once and index by EmployeeCode
                var employees = (await _employeeService.GetAllAsync())
                    .ToDictionary(e => e.EmployeeCode, StringComparer.OrdinalIgnoreCase);

                // 🔹 Load existing summaries ONCE and index by composite key
                var existingSummaries = (await _attendanceRepository
                    .GetAllMonthlyAttendanceSummariesAsync(companyId))
                    .ToDictionary(
                        s => (s.EmployeeId, s.Month, s.Year),
                        s => s
                    );

                foreach (var item in importList)
                {
                    try
                    {
                        if (!employees.TryGetValue(item.EmployeeCode, out var employee))
                        {
                            errors.Add(new MonthlySummaryImportError
                            {
                                EmployeeCode = item.EmployeeCode,
                                Message = "Employee not found."
                            });
                            continue;
                        }

                        var key = (employee.Id, item.Month, item.Year);

                        // 🔁 UPDATE FLOW
                        if (existingSummaries.TryGetValue(key, out var existing))
                        {
                            bool hasChanges =
                                existing.TotalMonthDays != item.TotalMonthDays ||
                                existing.PresentDays != item.PresentDays ||
                                existing.LeaveDays != item.LeaveDays ||
                                existing.AbsentDays != item.AbsentDays ||
                                existing.OTHours != item.OTHours;

                            if (hasChanges)
                            {
                                existing.TotalMonthDays = item.TotalMonthDays;
                                existing.PresentDays = item.PresentDays;
                                existing.LeaveDays = item.LeaveDays;
                                existing.AbsentDays = item.AbsentDays;
                                existing.OTHours = item.OTHours;
                                existing.UpdatedAt = DateTime.Now;
                                existing.UpdatedBy = userId;

                                await _attendanceRepository
                                    .UpdateMonthlyAttendanceSummaryAsync(existing);

                                processedCount++;
                            }

                            continue;
                        }

                        // ➕ INSERT FLOW
                        var model = new MonthlyAttendanceSummary
                        {
                            EmployeeId = employee.Id,
                            TotalMonthDays = item.TotalMonthDays,
                            PresentDays = item.PresentDays,
                            LeaveDays = item.LeaveDays,
                            AbsentDays = item.AbsentDays,
                            OTHours = item.OTHours,
                            Month = item.Month,
                            Year = item.Year,
                            CompanyId = companyId,
                            CreatedBy = userId,
                            CreatedAt = DateTime.Now
                        };

                        await _attendanceRepository
                            .SaveMonthlyAttendanceSummaryAsync(model, companyId);

                        // 🔥 CRITICAL FIX — keep in-memory cache in sync
                        existingSummaries.Add(key, model);

                        processedCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add(new MonthlySummaryImportError
                        {
                            EmployeeCode = item.EmployeeCode,
                            Message = $"Failed to process row: {ex.Message}"
                        });
                    }
                }

                return new MonthlySummaryImportResult
                {
                    ProcessedCount = processedCount,
                    Errors = errors
                };
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(
                    500,
                    $"Failed to import monthly summary. Error: {ex.Message}"
                );
            }
        }

        public class MonthlySummaryImportResult
        {
            public int ProcessedCount { get; set; }
            public List<MonthlySummaryImportError> Errors { get; set; } = new List<MonthlySummaryImportError>();
        }

        public class MonthlySummaryImportError
        {
            public string EmployeeCode { get; set; }
            public string Message { get; set; }
        }

        public async Task<byte[]> ExportMonthlySummaryToExcelAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var summaries = await _attendanceRepository.GetAllMonthlyAttendanceSummariesAsync(companyId);
                var employees = await _employeeService.GetAllAsync();

                var exportList = summaries.Select(s =>
                {
                    var emp = employees.FirstOrDefault(e => e.Id == s.EmployeeId);

                    return new MonthlyAttendanceSummaryExcelDto
                    {
                        EmployeeCode = emp?.EmployeeCode ?? "N/A",
                        EmployeeName = emp?.FullName ?? "N/A",
                        Month=s.Month,
                        Year=s.Year,
                        TotalMonthDays = s.TotalMonthDays,
                        PresentDays = s.PresentDays,
                        LeaveDays = s.LeaveDays,
                        AbsentDays = s.AbsentDays,
                        OTHours = s.OTHours
                    };
                }).ToList();

                return ExcelHelper.ExportToExcel(exportList, "MonthlySummary");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExportMonthlySummaryToExcelAsync] ERROR: {ex.Message}");
                throw new UserFriendlyException(500, "Failed to export monthly attendance summary.");
            }
        }


        public async Task<bool> CanEmployeeMarkAttendanceAsync(int employeeId, DateTime? date = null, DateTime? punchTime = null)
        {
            try
            {
                date ??= DateTime.UtcNow.Date;
                punchTime ??= DateTime.UtcNow;

                int companyId = GetCurrentCompanyId();

                // 1️⃣ Get shift mappings for employee
                var shiftMappings = await _employeeShiftMappingService.GetByEmployeeAsync(employeeId, date);
                if (!shiftMappings.Any())
                {
                    _logger.LogInformation("Employee {EmployeeId} has no shift assigned on {Date}", employeeId, date.Value.ToString("yyyy-MM-dd"));
                    throw new UserFriendlyException(400, "No shift assigned for this date. Attendance cannot be marked.");
                }

                // 2️⃣ Get all shifts for reference
                var allShifts = await _shiftService.GetAllShiftAsync();

                // 3️⃣ Convert punchTime to local (company) time
                TimeZoneInfo companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(punchTime.Value, companyTimeZone);
                TimeSpan checkTime = localTime.TimeOfDay;

                // 4️⃣ Fetch OT permission for employee
                var otPermission = await _employeeOTPermissionRepository.GetByEmployeeIdAsync(employeeId, companyId);
                bool isAllowedOT = otPermission != null && otPermission.IsAllowed;

                foreach (var mapping in shiftMappings)
                {
                    var shift = allShifts.FirstOrDefault(s => s.Id == mapping.ShiftId);
                    if (shift == null) continue;

                    // 5️⃣ Apply shift margins / grace period
                    TimeSpan shiftStart = shift.ShiftStart;
                    TimeSpan shiftEnd = shift.ShiftEnd;

                    if (shift.IsShiftMarginEnabled)
                    {
                        shiftStart -= shift.MarginBeforeShift ?? TimeSpan.Zero;
                        shiftEnd += shift.MarginAfterShift ?? TimeSpan.Zero;
                    }

                    // 6️⃣ Extend shift end if OT allowed
                    if (isAllowedOT && otPermission?.MaxOTHoursPerDay > 0)
                    {
                        shiftEnd += TimeSpan.FromHours((double)otPermission.MaxOTHoursPerDay.Value);
                    }

                    _logger.LogDebug("Employee {EmployeeId}: ShiftStart={ShiftStart}, ShiftEnd={ShiftEnd}, PunchTime={PunchTime}",
                        employeeId, shiftStart, shiftEnd, checkTime);

                    if (checkTime >= shiftStart && checkTime <= shiftEnd)
                        return true; // Allowed to punch
                }

                // If none of the shifts matched
                _logger.LogInformation("Employee {EmployeeId} attempted to mark attendance at {PunchTime} which is outside allowed shift+OT range", employeeId, checkTime);
                throw new UserFriendlyException(400, "You cannot mark attendance at this time. Please punch during your shift hours or allowed OT.");
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error checking attendance for EmployeeId={EmployeeId}", employeeId);
                throw new UserFriendlyException(500, "Failed to validate attendance timing. Please try again later.");
            }
        }


    }
}
