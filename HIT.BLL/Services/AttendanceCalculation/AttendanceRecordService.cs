using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Attendance;
using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.BLL.Interfaces.Policy;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.BLL.Services.Policy.LatePolicy;
using HIT.Common.DTOs.AttendanceCalculation;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.LatePolicy;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.ShiftModles;
using HIT.DAL.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace HIT.BLL.Services.AttendanceCalculation
{
    public class AttendanceRecordService : IAttendanceRecordService
    {
        private readonly IAttendanceRecordRepository _attendanceRecordRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IAttendanceService _attendanceService;
        private readonly IShiftService _shiftService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IHolidayListService _holidayListService;
        private readonly ILatePolicyService _latePolicyService;
        private readonly IShiftSegmentRepository _shiftSegmentRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAttendancePolicyService _attendancePolicyService;
        private readonly IEmployeeAttendancePolicyService _employeeAttendancePolicyService;
        private readonly IOTRateSlabMasterRepository _oTRateSlabMasterRepository;
        private readonly ILogger<AttendanceRecordService> _logger;

        public AttendanceRecordService(
            IAttendanceRecordRepository attendanceRecordRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor,
            IAttendanceService attendanceService,
            IShiftService shiftService,
            IAttendancePolicyService attendancePolicyService,
            IEmployeeAttendancePolicyService employeeAttendancePolicyService,
            ILeaveTypeService leaveTypeService,
            IHolidayListService holidayListService,
            ILatePolicyService latePolicyService,
            IShiftSegmentRepository shiftSegmentRepository,
            IDepartmentRepository departmentRepository,
            IEmployeeRepository employeeRepository,
            IOTRateSlabMasterRepository oTRateSlabMasterRepository,
            ILogger<AttendanceRecordService> logger
        )
        {
            _attendanceRecordRepository = attendanceRecordRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _attendanceService = attendanceService;
            _shiftService = shiftService;
            _leaveTypeService = leaveTypeService;
            _holidayListService = holidayListService;
            _latePolicyService = latePolicyService; // keep same name if you had different
            _shiftSegmentRepository = shiftSegmentRepository;
            _employeeAttendancePolicyService = employeeAttendancePolicyService;
            _departmentRepository = departmentRepository; // keep names consistent with your DI registrations
            _employeeRepository = employeeRepository;
            _attendancePolicyService = attendancePolicyService;
            _oTRateSlabMasterRepository = oTRateSlabMasterRepository;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task<(bool Success, string Message)> GenerateMonthlyAttendanceAsync(int month, int year)
        {
            _logger.LogInformation("📌 Starting monthly attendance generation for {Month}/{Year}", month, year);

            try
            {
                var employees = await _employeeRepository.GetAllAsync();

                if (employees == null || employees.Count == 0)
                {
                    _logger.LogWarning("⚠ No employees found. Cannot generate attendance.");
                    return (false, "No employees found to generate attendance.");
                }

                var start = new DateTime(year, month, 1);
                var end = start.AddMonths(1).AddDays(-1);

                int presentCount = 0;
                int absentCount = 0;
                int totalRecords = 0;

                foreach (var emp in employees)
                {
                    _logger.LogInformation("➡ Generating records for EmployeeId: {EmpId}", emp.Id);

                    for (var date = start; date <= end; date = date.AddDays(1))
                    {
                        // Fetch punches of ONE employee on ONE date
                        var punches = await _attendanceService.GetAttendancesByEmployeeIdAndDateAsync(emp.Id, date);

                        var inPunch = punches?
                            .Where(x => x.PunchType == "IN")
                            .OrderBy(x => x.InTime)
                            .FirstOrDefault();

                        var outPunch = punches?
                            .Where(x => x.PunchType == "OUT")
                            .OrderByDescending(x => x.OutTime)
                            .FirstOrDefault();

                        DateTime? inTime = inPunch?.InTime;
                        DateTime? outTime = outPunch?.OutTime;

                        double totalHours = 0;
                        string status;

                        if (inTime != null && outTime != null)
                        {
                            totalHours = (outTime.Value - inTime.Value).TotalHours;
                            status = "Present";
                            presentCount++;
                        }
                        else
                        {
                            status = "Absent";
                            absentCount++;
                        }

                        var record = new AttendanceRecord
                        {
                            EmployeeId = emp.Id,
                            AttendanceDate = date,
                            InTime = inTime,
                            OutTime = outTime,
                            TotalHoursWorked = totalHours,
                        };

                        await _attendanceRecordRepository.CreateAttendanceRecordAsync(record);

                        totalRecords++;

                        _logger.LogInformation("✔ Record saved | Emp:{EmpId} | Date:{Date} | Status:{Status}",
                            emp.Id, date.ToString("yyyy-MM-dd"), status);
                    }
                }

                string summary =
                    $"Attendance generated for {month}/{year}. " +
                    $"Total Records: {totalRecords}, Present: {presentCount}, Absent: {absentCount}.";

                _logger.LogInformation("🎉 Finished generating monthly attendance: {Summary}", summary);

                return (true, summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Error generating monthly attendance for {Month}/{Year}", month, year);
                return (false, "Failed to generate monthly attendance. Please try again or contact support.");
            }
        }


        public async Task<AttendanceRecordResponse> CreateAttendanceRecordAsync(AttendanceRecordRequest request)
        {
            using var scope = _logger.BeginScope("CreateAttendanceRecord|Emp:{EmployeeId}|Date:{Date}", request.EmployeeId, request.AttendanceDate.ToString("yyyy-MM-dd"));
            _logger.LogInformation("START CreateAttendanceRecordAsync");

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                _logger.LogInformation("Context | CompanyId:{CompanyId} | UserId:{UserId}", companyId, userId);

                // 1 - Fetch punches
                var punches = await _attendanceService.GetAttendancesByEmployeeIdAndDateAsync(request.EmployeeId, request.AttendanceDate);
                if (punches == null || !punches.Any())
                {
                    _logger.LogWarning("No punches found for employee on date. EmployeeId:{EmployeeId} Date:{Date}",
                        request.EmployeeId, request.AttendanceDate);
                    throw new Exception("No punches found for this employee today");
                }

                // 2 - IN & OUT
                var inPunch = punches.Where(a => a.PunchType.Equals("IN", StringComparison.OrdinalIgnoreCase) && a.InTime.HasValue)
                                     .OrderBy(a => a.InTime)
                                     .FirstOrDefault();

                var outPunch = punches.Where(a => a.PunchType.Equals("OUT", StringComparison.OrdinalIgnoreCase) && a.OutTime.HasValue)
                                      .OrderByDescending(a => a.OutTime)
                                      .FirstOrDefault();

                if (inPunch == null || outPunch == null)
                {
                    _logger.LogWarning("Incomplete punches found (IN or OUT missing). EmployeeId:{EmployeeId} Date:{Date}", request.EmployeeId, request.AttendanceDate);
                    throw new Exception("Incomplete punches: Missing IN or OUT punch for today");
                }

                // 3 - Employee
                // 3 - Employee
                var employee = await _employeeRepository.GetEmployeeBasicAsync(request.EmployeeId, companyId);

                if (employee == null)
                {
                    _logger.LogWarning("Employee not found. EmployeeId:{EmployeeId} CompanyId:{CompanyId}", request.EmployeeId, companyId);
                    throw new Exception("Employee not found");
                }

                _logger.LogInformation("Employee fetched: {Name} (Dept:{Dept} Loc:{Loc})", employee.FullName, employee.DepartmentId, employee.WorkLocationId);

                // 4 - Employee policies
                var employeePolicies = await _employeeAttendancePolicyService.GetPoliciesByEmployeeAsync(request.EmployeeId);
                _logger.LogDebug("Employee policies: {Policies}", JsonSerializer.Serialize(employeePolicies));

                // Ensure shift id
                if (!inPunch.ShiftId.HasValue)
                {
                    _logger.LogDebug("InPunch.ShiftId is null. Fetching employee shift mapping.");
                    var empShiftId = await _shiftService.GetEmployeeShiftIdAsync(request.EmployeeId, request.AttendanceDate);
                    inPunch.ShiftId = empShiftId;
                    _logger.LogDebug("Employee shift id: {ShiftId}", empShiftId);
                }
                _logger.LogDebug("Employee: Id={Id}, Dept={Dept}, Loc={Loc}, ShiftId={ShiftId}",
    employee.Id, employee.DepartmentId, employee.WorkLocationId, inPunch.ShiftId);
                _logger.LogDebug("Total mappings found: {Count}", employeePolicies.Mappings.Count);

                _logger.LogInformation("----- POLICY MAPPING DEBUG START -----");
                _logger.LogInformation("Employee: Id={Id}, Dept={Dept}, Loc={Loc}, InPunch.ShiftId={ShiftId}, AttendanceDate={AttendanceDate}", employee.Id, employee.DepartmentId, employee.WorkLocationId, inPunch.ShiftId, request.AttendanceDate);
                foreach (var p in employeePolicies.Mappings)
                {
                    var deptIds = p.DepartmentIds ?? new List<int>();
                    var locIds = p.LocationIds ?? new List<int>();
                    var shiftIds = p.ShiftIds ?? new List<int>();

                    bool deptMatch = !deptIds.Any() || deptIds.Contains(employee.DepartmentId);
                    bool locMatch = !locIds.Any() || locIds.Contains(employee.WorkLocationId);
                    bool shiftMatch = !shiftIds.Any() || (inPunch.ShiftId.HasValue && shiftIds.Contains(inPunch.ShiftId.Value));
                    bool isActive = p.IsActive;
                    bool dateFromOk = p.EffectiveFrom <= request.AttendanceDate;
                    bool dateToOk = (p.EffectiveTo == null || p.EffectiveTo >= request.AttendanceDate);

                    _logger.LogInformation(
                        "Policy MappingId={MappingId}, PolicyId={PolicyId}, IsActive={IsActive}, DeptIds=[{DeptIds}], LocIds=[{LocIds}], ShiftIds=[{ShiftIds}], EffectiveFrom={EffFrom}, EffectiveTo={EffTo}:: " +
                        "deptMatch={DeptMatch}, locMatch={LocMatch}, shiftMatch={ShiftMatch}, dateFromOk={DateFromOk}, dateToOk={DateToOk}",
                        p.MappingId, p.PolicyId, isActive, string.Join(",", deptIds), string.Join(",", locIds), string.Join(",", shiftIds), p.EffectiveFrom, p.EffectiveTo,
                        deptMatch, locMatch, shiftMatch, dateFromOk, dateToOk
                    );
                }
                _logger.LogInformation("----- POLICY MAPPING DEBUG END -----");

                var applicablePolicy = employeePolicies.Mappings
       .Where(p =>
       {
           var deptIds = p.DepartmentIds ?? new List<int>();
           var locIds = p.LocationIds ?? new List<int>();
           var shiftIds = p.ShiftIds ?? new List<int>();

           bool deptMatch = !deptIds.Any() || deptIds.Contains(employee.DepartmentId);
           bool locMatch = !locIds.Any() || locIds.Contains(employee.WorkLocationId);
           bool shiftMatch = !shiftIds.Any() || (inPunch.ShiftId.HasValue && shiftIds.Contains(inPunch.ShiftId.Value));

           bool all = p.IsActive
               && p.EffectiveFrom <= request.AttendanceDate
               && (p.EffectiveTo == null || p.EffectiveTo >= request.AttendanceDate)
               && deptMatch
               && locMatch
               && shiftMatch;

           if (all)
           {
               _logger.LogInformation("Policy PASSED: MappingId={MappingId}, PolicyId={PolicyId}", p.MappingId, p.PolicyId);
           }

           return all;
       })
       .OrderByDescending(p => p.EffectiveFrom)
       .FirstOrDefault();

                if (applicablePolicy == null)
                {
                    _logger.LogWarning("No applicable attendance policy found for EmployeeId:{EmployeeId} Date:{Date}", request.EmployeeId, request.AttendanceDate);
                    throw new Exception("No applicable attendance policy found for employee.");
                }
                _logger.LogInformation("Applicable Policy: {PolicyName} ({PolicyId})", applicablePolicy.PolicyName, applicablePolicy.PolicyId);

                // 4a - Input config check
                if (applicablePolicy.AttendanceInputConfig != null && !applicablePolicy.AttendanceInputConfig.AllowMobilePunch)
                {
                    _logger.LogWarning("Mobile punch not allowed by policy for EmployeeId:{EmployeeId}", request.EmployeeId);
                    throw new Exception("Mobile punch not allowed by policy");
                }

                // 4b - Salary integration flags
                bool autoOT = applicablePolicy.SalaryIntegration?.AutoCalculateOT ?? false;
                bool autoLateDeduction = applicablePolicy.SalaryIntegration?.AutoCalculateLateDeduction ?? false;
                _logger.LogInformation("Salary integration flags | AutoOT:{AutoOT} | AutoLateDeduction:{AutoLateDeduction}", autoOT, autoLateDeduction);

                // 5 - late policy
                var latePolicy = await _latePolicyService.GetLatePolicyForEmployeeAsync(request.EmployeeId, request.AttendanceDate);
                if (latePolicy != null)
                    _logger.LogInformation("LatePolicy applied: {PolicyName}", latePolicy.PolicyName);
                else
                    _logger.LogDebug("No late policy found for employee.");

                // 6 - shift info
                var shiftDto = await _shiftService.GetShiftByIdAsync(inPunch.ShiftId.Value);
                if (shiftDto == null)
                {
                    _logger.LogError("Shift not found. ShiftId:{ShiftId}", inPunch.ShiftId);
                    throw new Exception("Shift info not found");
                }
                var shift = new Shift
                {
                    Id = shiftDto.Id,
                    ShiftStart = shiftDto.ShiftStart,
                    ShiftEnd = shiftDto.ShiftEnd,
                    CoreStart = shiftDto.CoreStart,
                    CoreEnd = shiftDto.CoreEnd
                };
                _logger.LogInformation("Shift fetched | Start:{Start} End:{End}", shift.ShiftStart, shift.ShiftEnd);

                // 7 - holiday/weekend
                var holiday = await _holidayListService.GetHolidayByDateAsync(request.AttendanceDate);
                bool isWeekend = request.AttendanceDate.DayOfWeek == DayOfWeek.Saturday || request.AttendanceDate.DayOfWeek == DayOfWeek.Sunday;
                _logger.LogInformation("Holiday:{Holiday} IsWeekend:{IsWeekend}", holiday?.HolidayName ?? "none", isWeekend);

                // 8 - build attendance record
                var attendanceRecord = new AttendanceRecord
                {
                    EmployeeId = inPunch.EmployeeId,
                    AttendanceId = inPunch.AttendanceId,
                    AttendanceDate = request.AttendanceDate,
                    CompanyId = companyId,
                    DepartmentId = employee.DepartmentId,
                    InPunchType = inPunch.PunchType,
                    OutPunchType = outPunch.PunchType,
                    ShiftId = inPunch.ShiftId.Value,
                    InTime = inPunch.InTime,
                    OutTime = outPunch.OutTime,
                    TotalHoursWorked = (inPunch.InTime.HasValue && outPunch.OutTime.HasValue)
                                        ? (outPunch.OutTime.Value - inPunch.InTime.Value).TotalHours
                                        : 0,
                    IsHoliday = holiday != null,
                    HolidayId = holiday?.HolidayId,
                    IsWeekend = isWeekend,
                    Remarks = request.Remarks ?? string.Empty,
                    ProcessedOn = DateTime.UtcNow,
                    AppliedPolicyId = applicablePolicy.PolicyId,
                    AppliedPolicyName = applicablePolicy.PolicyName ?? string.Empty,
                    ProcessedBy = userId
                };
                _logger.LogDebug("AttendanceRecord built: {Record}", JsonSerializer.Serialize(attendanceRecord));

                // 9 - save attendance record
                var recordId = await _attendanceRecordRepository.CreateAttendanceRecordAsync(attendanceRecord);
                attendanceRecord.AttendanceRecordId = recordId;
                _logger.LogInformation("AttendanceRecord saved. Id:{RecordId}", recordId);

                // 10 - build shift segment
                var shiftSegment = new ShiftSegment
                {
                    AttendanceRecordId = recordId,
                    ShiftId = shift.Id,
                    ShiftStart = shift.ShiftStart,
                    ShiftEnd = shift.ShiftEnd,
                    CoreStart = shift.CoreStart,
                    CoreEnd = shift.CoreEnd,
                    LateMinutes = latePolicy != null ? CalculateLateMinutes((DateTime)inPunch.InTime, shift, latePolicy) : 0,
                    EarlyLeaveMinutes = CalculateEarlyLeaveMinutes((DateTime)outPunch.OutTime, shift),
                    OTMinutes = autoOT ? CalculateOTMinutes(outPunch.OutTime, shift) : 0,
                    CoreHoursViolated = inPunch.InTime.HasValue && shift.CoreStart.HasValue
                           && inPunch.InTime.Value.TimeOfDay > shift.CoreStart.Value,
                    CompanyId = companyId
                };
                _logger.LogDebug(
    "ShiftSegment built | EmployeeId:{EmployeeId} Date:{Date} ShiftId:{ShiftId} " +
    "LateMinutes:{LateMinutes} EarlyLeaveMinutes:{EarlyLeaveMinutes} OTMinutes:{OTMinutes} " +
    "CoreViolated:{CoreViolated} CompanyId:{CompanyId}",
    attendanceRecord.EmployeeId,
    request.AttendanceDate.ToString("yyyy-MM-dd"),
    shiftSegment.ShiftId,
    shiftSegment.LateMinutes,
    shiftSegment.EarlyLeaveMinutes,
    shiftSegment.OTMinutes,
    shiftSegment.CoreHoursViolated,
    shiftSegment.CompanyId
);
                _logger.LogDebug("ShiftSegment built: {Segment}", JsonSerializer.Serialize(shiftSegment));
                await HandleLateAndEarlyAsync(companyId, request, shiftSegment, attendanceRecord);
                _logger.LogDebug("Saving Late/Early Entry | EmployeeId:{EmpId} Date:{Date} Late:{Late} Early:{Early}",
    attendanceRecord.EmployeeId,
    request.AttendanceDate.ToString("yyyy-MM-dd"),
    shiftSegment.LateMinutes,
    shiftSegment.EarlyLeaveMinutes
);
                // -----------------------------
                // EXISTING DEDUCTION LOGIC (unchanged)
                // -----------------------------
                try
                {
                    if (latePolicy != null && autoLateDeduction)
                    {
                        double deductionAmount = CalculateDeductionAmount(shiftSegment, latePolicy, (double)attendanceRecord.TotalHoursWorked);
                        // If previous logic set deduction amount, keep additive behavior similar to your earlier code
                        attendanceRecord.DeductionAmount = (attendanceRecord.DeductionAmount ?? 0) + deductionAmount;
                        attendanceRecord.IsDeductedHalfDay = attendanceRecord.IsDeductedHalfDay || (latePolicy.DeductHalfDay && deductionAmount > 0);
                        attendanceRecord.IsDeductedFullDay = attendanceRecord.IsDeductedFullDay || (latePolicy.DeductFullDay && !attendanceRecord.IsDeductedHalfDay && deductionAmount > 0);

                        _logger.LogDebug("Deduction calculated | Amount:{Amount} HalfDay:{Half} FullDay:{Full}", deductionAmount, attendanceRecord.IsDeductedHalfDay, attendanceRecord.IsDeductedFullDay);
                    }
                }
                catch (Exception exDed)
                {
                    _logger.LogError(exDed, "Error while calculating deductions for Emp:{Emp} Date:{Date}", request.EmployeeId, request.AttendanceDate);
                }

                // persist shiftSegment
                await _shiftSegmentRepository.CreateShiftSegmentAsync(shiftSegment);
                attendanceRecord.ShiftSegments = new List<ShiftSegment> { shiftSegment };

                // Update attendance record with possible deduction/flags (if UpdateAttendanceRecordAsync exists, else keep current persisted record as-is)
                try
                {
                    if (attendanceRecord.DeductionAmount.HasValue || attendanceRecord.IsDeductedHalfDay || attendanceRecord.IsDeductedFullDay)
                    {
                        await _attendanceRecordRepository.UpdateAttendanceRecordAsync(attendanceRecord);
                        _logger.LogInformation("AttendanceRecord updated with deductions/flags | RecordId:{RecordId}", attendanceRecord.AttendanceRecordId);
                    }
                }
                catch (Exception exUpd)
                {
                    _logger.LogError(exUpd, "Failed to update attendance record with deductions for RecordId:{RecordId}", attendanceRecord.AttendanceRecordId);
                }

                // response
                var response = new AttendanceRecordResponse
                {
                    AttendanceRecordId = attendanceRecord.AttendanceRecordId,
                    EmployeeId = attendanceRecord.EmployeeId,
                    AttendanceDate = attendanceRecord.AttendanceDate,
                    CompanyId = attendanceRecord.CompanyId,
                    DepartmentId = attendanceRecord.DepartmentId,
                    InTime = attendanceRecord.InTime,
                    OutTime = attendanceRecord.OutTime,
                    InPunchType = attendanceRecord.InPunchType ?? string.Empty,
                    OutPunchType = attendanceRecord.OutPunchType ?? string.Empty,
                    TotalHoursWorked = attendanceRecord.TotalHoursWorked,
                    DeductionAmount = attendanceRecord.DeductionAmount ?? 0,
                    IsDeductedHalfDay = attendanceRecord.IsDeductedHalfDay,
                    IsDeductedFullDay = attendanceRecord.IsDeductedFullDay,
                    AppliedPolicyId = attendanceRecord.AppliedPolicyId ?? 0,
                    AppliedPolicyName = attendanceRecord.AppliedPolicyName ?? string.Empty,
                    ShiftSegments = attendanceRecord.ShiftSegments.Select(s => new ShiftSegmentDto
                    {
                        ShiftId = s.ShiftId,
                        ShiftStart = s.ShiftStart,
                        ShiftEnd = s.ShiftEnd,
                        CoreStart = s.CoreStart,
                        CoreEnd = s.CoreEnd,
                        LateMinutes = s.LateMinutes,
                        EarlyLeaveMinutes = s.EarlyLeaveMinutes,
                        OTMinutes = s.OTMinutes,
                        CoreHoursViolated = s.CoreHoursViolated
                    }).ToList(),
                    IsHoliday = attendanceRecord.IsHoliday,
                    HolidayId = attendanceRecord.HolidayId,
                    IsWeekend = attendanceRecord.IsWeekend,
                    Remarks = attendanceRecord.Remarks ?? string.Empty,
                    ProcessedOn = attendanceRecord.ProcessedOn,
                    ProcessedBy = attendanceRecord.ProcessedBy
                };

                _logger.LogInformation("END CreateAttendanceRecordAsync | RecordId:{RecordId}", attendanceRecord.AttendanceRecordId);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create attendance record | Emp:{EmployeeId} Date:{Date}", request.EmployeeId, request.AttendanceDate);
                throw new Exception("Failed to create attendance record", ex);
            }
        }
        private async Task HandleLateAndEarlyAsync(
        int companyId,
        AttendanceRecordRequest request,
        ShiftSegment shiftSegment,
        AttendanceRecord attendanceRecord)
        {
            try
            {
                // 1️⃣ Fetch employee attendance policies
                var employeePolicies = await _employeeAttendancePolicyService.GetPoliciesByEmployeeAsync(request.EmployeeId);

                if (employeePolicies == null || employeePolicies.Mappings.Count == 0)
                {
                    _logger.LogInformation("No attendance policies found for Employee {Emp}", request.EmployeeId);
                    return;
                }

                // 2️⃣ Pick the first mapping (or implement your own logic if multiple mappings exist)
                var attendancePolicyMapping = employeePolicies.Mappings.First();

                // 3️⃣ Get LatePolicyId from mapped policy
                var latePolicyId = attendancePolicyMapping.LatePolicyIds.FirstOrDefault();
                if (latePolicyId == 0)
                {
                    _logger.LogInformation("No LatePolicyId mapped in attendance policy for Employee {Emp}", request.EmployeeId);
                    return;
                }

                // 4️⃣ Fetch late policy by ID
                var latePolicy = await _latePolicyService.GetLatePolicyByIdAsync(latePolicyId, request.AttendanceDate);
                if (latePolicy == null)
                {
                    _logger.LogInformation(
                        "Late policy with Id={LatePolicyId} not found or inactive for Employee {Emp} on {Date}",
                        latePolicyId, request.EmployeeId, request.AttendanceDate);
                    return;
                }

                _logger.LogInformation(
                    "Late policy found: {PolicyName} (Id={PolicyId}) for Employee {Emp}",
                    latePolicy.PolicyName, latePolicy.LatePolicyId, request.EmployeeId);

                // 5️⃣ Determine grace & allowed strikes
                int graceMinutes = latePolicy.GraceMinutesPerDay;
                int allowedGrace = latePolicy.MaxGraceOccurrences > 0
                    ? latePolicy.MaxGraceOccurrences
                    : (latePolicy.MaxLateAllowedPerMonth > 0 ? latePolicy.MaxLateAllowedPerMonth : 3);

                int month = request.AttendanceDate.Month;
                int year = request.AttendanceDate.Year;

                // 6️⃣ Get previous late/early counts safely
                var (previousLateCount, previousEarlyCount) = await _attendanceRecordRepository
                    .GetMonthlyLateEarlyCountAsync(companyId, request.EmployeeId, month, year);

                // ⚠ Make sure counts are not null
                previousLateCount = previousLateCount ;
                previousEarlyCount = previousEarlyCount ;

                _logger.LogInformation(
                    "Previous LateCount={Late}, EarlyCount={Early} for Employee={Emp}",
                    previousLateCount, previousEarlyCount, request.EmployeeId);

                // 7️⃣ Handle Late Entry
                if (shiftSegment.LateMinutes > graceMinutes)
                {
                    var lateEntry = new EmployeeLateHistory
                    {
                        CompanyId = companyId,
                        EmployeeId = request.EmployeeId,
                        LateDate = request.AttendanceDate.Date,
                        LateMinutes = shiftSegment.LateMinutes
                    };

                    _logger.LogInformation("Saving LateEntry: {@Entry}", lateEntry);
                    await _attendanceRecordRepository.SaveLateEntryAsync(lateEntry);
                    previousLateCount++;
                }
                else
                {
                    _logger.LogInformation(
                        "LateMinutes={Minutes} <= Grace={Grace}, skipping late entry.",
                        shiftSegment.LateMinutes, graceMinutes);
                }

                // 8️⃣ Handle Early Leave Entry
                if (shiftSegment.EarlyLeaveMinutes > graceMinutes)
                {
                    var earlyLeaveEntry = new EmployeeEarlyLeaveHistory
                    {
                        CompanyId = companyId,
                        EmployeeId = request.EmployeeId,
                        LeaveDate = request.AttendanceDate.Date,
                        EarlyMinutes = shiftSegment.EarlyLeaveMinutes
                    };

                    _logger.LogInformation("Saving EarlyLeaveEntry: {@Entry}", earlyLeaveEntry);
                    await _attendanceRecordRepository.SaveEarlyLeaveEntryAsync(earlyLeaveEntry);
                    previousEarlyCount++;
                }
                else
                {
                    _logger.LogInformation(
                        "EarlyLeaveMinutes={Minutes} <= Grace={Grace}, skipping early leave entry.",
                        shiftSegment.EarlyLeaveMinutes, graceMinutes);
                }

                // 9️⃣ Apply strikes and deductions
                int totalStrikes = previousLateCount + previousEarlyCount;
                if (totalStrikes > allowedGrace)
                {
                    attendanceRecord.IsDeductedHalfDay = true;
                    attendanceRecord.DeductionAmount = latePolicy.DeductionAmount;
                    attendanceRecord.Remarks += " | Late/Early strikes exceeded allowed grace - half day applied.";
                }

                // Policy-specific early leave deduction
                if (latePolicy.DeductHalfDay && shiftSegment.EarlyLeaveMinutes > graceMinutes)
                {
                    attendanceRecord.IsDeductedHalfDay = true;
                    attendanceRecord.DeductionAmount ??= latePolicy.DeductionAmount;
                    attendanceRecord.Remarks += " | Early leave triggered half day deduction by policy.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error in HandleLateAndEarlyAsync for Employee={Emp} on {Date}",
                    request.EmployeeId, request.AttendanceDate);
            }
        }

        // ================= Helper Methods =================
        private int CalculateLateMinutes(DateTime inTime, Shift shift, LatePolicyMasterResponse? latePolicy)
        {
            TimeSpan punchTime = inTime.TimeOfDay;
            double rawMinutesLate = (punchTime - shift.ShiftStart).TotalMinutes;
            int grace = latePolicy?.GraceMinutesPerDay ?? 0;
            int minutesLate = (int)Math.Round(rawMinutesLate) - grace;
            return Math.Max(minutesLate, 0);
        }

        private int CalculateEarlyLeaveMinutes(DateTime outTime, Shift shift)
        {
            TimeSpan punchTime = outTime.TimeOfDay;
            if (punchTime >= shift.ShiftEnd)
                return 0;
            double minutesEarly = (shift.ShiftEnd - punchTime).TotalMinutes;
            return (int)Math.Round(minutesEarly);
        }

        private int CalculateOTMinutes(DateTime? outTime, Shift shift)
        {
            if (!outTime.HasValue || shift == null) return 0;
            TimeSpan punchTime = outTime.Value.TimeOfDay;
            TimeSpan shiftStart = shift.ShiftStart;
            TimeSpan shiftEnd = shift.ShiftEnd;

            if (shiftEnd <= shiftStart)
            {
                shiftEnd = shiftEnd.Add(new TimeSpan(24, 0, 0));
                if (punchTime < shiftStart)
                    punchTime = punchTime.Add(new TimeSpan(24, 0, 0));
            }

            if (punchTime <= shiftEnd) return 0;
            double otMinutes = (punchTime - shiftEnd).TotalMinutes;
            return (int)Math.Round(otMinutes);
        }

        private double CalculateDeductionAmount(ShiftSegment segment, LatePolicyMasterResponse policy, double totalHoursWorked)
        {
            double amount = 0;
            if (segment.LateMinutes > policy.LateThresholdMinutes)
            {
                amount += (double)policy.DeductionAmount;
            }

            if (segment.EarlyLeaveMinutes > 0 && policy.DeductHalfDay)
            {
                amount += (double)(policy.DeductionAmount / 2);
            }

            return amount;
        }

        public async Task<AttendanceRecordResponse> GetAttendanceRecordByIdAsync(int attendanceRecordId)
        {
            int companyId = GetCurrentCompanyId();
            var record = await _attendanceRecordRepository.GetAttendanceRecordByIdAsync(attendanceRecordId, companyId);
            if (record == null)
            {
                _logger.LogWarning("AttendanceRecord not found | Id:{Id} CompanyId:{CompanyId}", attendanceRecordId, companyId);
                throw new Exception("Attendance record not found");
            }

            var shiftSegments = await _shiftSegmentRepository.GetShiftSegmentsByAttendanceIdAsync(attendanceRecordId, companyId);
            return new AttendanceRecordResponse
            {
                AttendanceRecordId = record.AttendanceRecordId,
                EmployeeId = record.EmployeeId,
                AttendanceDate = record.AttendanceDate,
                CompanyId = record.CompanyId,
                DepartmentId = record.DepartmentId,
                InTime = record.InTime,
                OutTime = record.OutTime,
                InPunchType = record.InPunchType ?? string.Empty,
                OutPunchType = record.OutPunchType ?? string.Empty,
                TotalHoursWorked = record.TotalHoursWorked,
                DeductionAmount = record.DeductionAmount ?? 0,
                IsDeductedHalfDay = record.IsDeductedHalfDay,
                IsDeductedFullDay = record.IsDeductedFullDay,
                AppliedPolicyId = record.AppliedPolicyId ?? 0,
                AppliedPolicyName = record.AppliedPolicyName ?? string.Empty,
                ShiftSegments = shiftSegments.Select(s => new ShiftSegmentDto
                {
                    ShiftId = s.ShiftId,
                    ShiftStart = s.ShiftStart,
                    ShiftEnd = s.ShiftEnd,
                    CoreStart = s.CoreStart,
                    CoreEnd = s.CoreEnd,
                    LateMinutes = s.LateMinutes,
                    EarlyLeaveMinutes = s.EarlyLeaveMinutes,
                    OTMinutes = s.OTMinutes,
                    CoreHoursViolated = s.CoreHoursViolated
                }).ToList(),
                IsHoliday = record.IsHoliday,
                HolidayId = record.HolidayId,
                IsWeekend = record.IsWeekend,
                Remarks = record.Remarks ?? string.Empty,
                ProcessedOn = record.ProcessedOn,
                ProcessedBy = record.ProcessedBy
            };
        }

        public async Task<List<AttendanceRecordResponse>> GetAllAttendanceRecordsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("Fetching all attendance records for CompanyId:{CompanyId}", companyId);

                var records = await _attendanceRecordRepository.GetAllAttendanceRecordsAsync(companyId);
                if (records == null || !records.Any())
                {
                    _logger.LogWarning("No attendance records found for CompanyId:{CompanyId}", companyId);
                    throw new Exception("No attendance records found");
                }

                var result = new List<AttendanceRecordResponse>();
                foreach (var record in records)
                {
                    var shiftSegments = await _shiftSegmentRepository.GetShiftSegmentsByAttendanceIdAsync(record.AttendanceRecordId, companyId);

                    var response = new AttendanceRecordResponse
                    {
                        AttendanceRecordId = record.AttendanceRecordId,
                        EmployeeId = record.EmployeeId,
                        AttendanceDate = record.AttendanceDate,
                        CompanyId = record.CompanyId,
                        DepartmentId = record.DepartmentId,
                        InTime = record.InTime,
                        OutTime = record.OutTime,
                        InPunchType = record.InPunchType ?? string.Empty,
                        OutPunchType = record.OutPunchType ?? string.Empty,
                        TotalHoursWorked = record.TotalHoursWorked,
                        DeductionAmount = record.DeductionAmount ?? 0,
                        IsDeductedHalfDay = record.IsDeductedHalfDay,
                        IsDeductedFullDay = record.IsDeductedFullDay,
                        AppliedPolicyId = record.AppliedPolicyId ?? 0,
                        AppliedPolicyName = record.AppliedPolicyName ?? string.Empty,
                        IsHoliday = record.IsHoliday,
                        HolidayId = record.HolidayId,
                        IsWeekend = record.IsWeekend,
                        Remarks = record.Remarks ?? string.Empty,
                        ProcessedOn = record.ProcessedOn,
                        ProcessedBy = record.ProcessedBy,
                        ShiftSegments = shiftSegments.Select(s => new ShiftSegmentDto
                        {
                            ShiftId = s.ShiftId,
                            ShiftStart = s.ShiftStart,
                            ShiftEnd = s.ShiftEnd,
                            CoreStart = s.CoreStart,
                            CoreEnd = s.CoreEnd,
                            LateMinutes = s.LateMinutes,
                            EarlyLeaveMinutes = s.EarlyLeaveMinutes,
                            OTMinutes = s.OTMinutes,
                            CoreHoursViolated = s.CoreHoursViolated
                        }).ToList()
                    };

                    result.Add(response);
                }

                _logger.LogInformation("Fetched {Count} attendance records for CompanyId:{CompanyId}", result.Count, companyId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch attendance records");
                throw new Exception("Failed to fetch attendance records", ex);
            }
        }

        public async Task<(List<AttendanceRecordResponse> Records, string Message)> GenerateMonthlyAttendanceAsync(MonthlyAttendanceRecordRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var results = new List<AttendanceRecordResponse>();
            var failedDates = new List<string>();
            string userMessage = "Monthly attendance generated successfully.";

            try
            {
                _logger.LogInformation("Generating monthly attendance for EmployeeId:{EmpId} Year:{Year} Month:{Month}",
                    request.EmployeeId, request.Year, request.Month);

                int daysInMonth = DateTime.DaysInMonth(request.Year, request.Month);

                for (int day = 1; day <= daysInMonth; day++)
                {
                    var date = new DateTime(request.Year, request.Month, day);

                    try
                    {
                        var dailyRequest = new AttendanceRecordRequest
                        {
                            EmployeeId = request.EmployeeId,
                            AttendanceDate = date,
                            Remarks = "Auto-generated for month"
                        };

                        var record = await CreateAttendanceRecordAsync(dailyRequest);
                        results.Add(record);

                        _logger.LogInformation("✅ Attendance record created for {Date}", date.ToString("yyyy-MM-dd"));
                    }
                    catch (Exception exDaily)
                    {
                        _logger.LogError(exDaily, "❌ Failed to create attendance for EmployeeId:{EmpId} on {Date}",
                            request.EmployeeId, date.ToString("yyyy-MM-dd"));
                        failedDates.Add(date.ToString("yyyy-MM-dd"));
                    }
                }

                if (failedDates.Any())
                {
                    userMessage = $"Monthly attendance generated with errors on: {string.Join(", ", failedDates)}.";
                }

                _logger.LogInformation("Monthly attendance generation completed | Total Records:{Count}", results.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Failed to generate monthly attendance for EmployeeId:{EmpId}", request.EmployeeId);
                userMessage = "Failed to generate monthly attendance. Please try again or contact support.";
            }

            return (results, userMessage);
        }
        public async Task<List<AttendanceRecordResponse>> GetAttendanceRecordsForEmployeeMonthAsync(int employeeId, int month, int year)
        {
            int companyId = GetCurrentCompanyId();
            _logger.LogInformation(
                "Fetching monthly attendance records for EmployeeId:{EmpId} | CompanyId:{CompanyId} | Month:{Month} | Year:{Year}",
                employeeId, companyId, month, year
            );

            // Call the repo method we just created
            var records = await _attendanceRecordRepository.GetAttendanceRecordsForEmployeeMonthWithSegmentsAsync(employeeId, month, year, companyId);

            if (records == null || !records.Any())
            {
                _logger.LogWarning(
                    "No monthly attendance records found for EmployeeId:{EmpId} | CompanyId:{CompanyId} | Month:{Month} | Year:{Year}",
                    employeeId, companyId, month, year
                );
                return new List<AttendanceRecordResponse>(); // return empty list instead of throwing
            }

            var result = new List<AttendanceRecordResponse>();

            foreach (var record in records)
            {
                var response = new AttendanceRecordResponse
                {
                    AttendanceRecordId = record.AttendanceRecordId,
                    EmployeeId = record.EmployeeId,
                    AttendanceDate = record.AttendanceDate,
                    CompanyId = record.CompanyId,
                    DepartmentId = record.DepartmentId,
                    InTime = record.InTime,
                    OutTime = record.OutTime,
                    InPunchType = record.InPunchType ?? string.Empty,
                    OutPunchType = record.OutPunchType ?? string.Empty,
                    TotalHoursWorked = record.TotalHoursWorked,
                    DeductionAmount = record.DeductionAmount ?? 0,
                    IsDeductedHalfDay = record.IsDeductedHalfDay,
                    IsDeductedFullDay = record.IsDeductedFullDay,
                    AppliedPolicyId = record.AppliedPolicyId ?? 0,
                    AppliedPolicyName = record.AppliedPolicyName ?? string.Empty,
                    IsHoliday = record.IsHoliday,
                    HolidayId = record.HolidayId,
                    IsWeekend = record.IsWeekend,
                    Remarks = record.Remarks ?? string.Empty,
                    ProcessedOn = record.ProcessedOn,
                    ProcessedBy = record.ProcessedBy,
                    ShiftSegments = record.ShiftSegments?.Select(s => new ShiftSegmentDto
                    {
                        ShiftId = s.ShiftId,
                        ShiftStart = s.ShiftStart,
                        ShiftEnd = s.ShiftEnd,
                        CoreStart = s.CoreStart,
                        CoreEnd = s.CoreEnd,
                        LateMinutes = s.LateMinutes,
                        EarlyLeaveMinutes = s.EarlyLeaveMinutes,
                        OTMinutes = s.OTMinutes,
                        CoreHoursViolated = s.CoreHoursViolated
                    }).ToList() ?? new List<ShiftSegmentDto>()
                };

                result.Add(response);
            }

            _logger.LogInformation(
                "Fetched {Count} monthly attendance records for EmployeeId:{EmpId} | Month:{Month} | Year:{Year}",
                result.Count, employeeId, month, year
            );

            return result;
        }




        public async Task<List<AttendanceRecordResponse>> GenerateAttendanceForDateAsync(DateTime date)
        {
            int companyId = GetCurrentCompanyId();
            _logger.LogInformation("Generating attendance for all employees | Date:{Date} CompanyId:{CompanyId}", date.ToString("yyyy-MM-dd"), companyId);

            var employees = await _employeeRepository.GetAllAsync();
            if (employees == null || !employees.Any())
            {
                _logger.LogWarning("No employees found for CompanyId:{CompanyId}", companyId);
                throw new Exception("No employees found");
            }

            var results = new List<AttendanceRecordResponse>();

            foreach (var employee in employees)
            {
                try
                {
                    var dailyRequest = new AttendanceRecordRequest
                    {
                        EmployeeId = employee.Id,
                        AttendanceDate = date,
                        Remarks = "Auto-generated for date"
                    };

                    var record = await CreateAttendanceRecordAsync(dailyRequest);
                    results.Add(record);

                    _logger.LogInformation("✅ Attendance created | EmployeeId:{EmpId} Date:{Date}", employee.Id, date.ToString("yyyy-MM-dd"));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Failed to create attendance | EmployeeId:{EmpId} Date:{Date}", employee.Id, date.ToString("yyyy-MM-dd"));
                    // continue to next employee
                }
            }

            _logger.LogInformation("Attendance generation completed for date {Date} | Total records: {Count}", date.ToString("yyyy-MM-dd"), results.Count);
            return results;
        }



        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
            {
                _logger.LogError("Company context missing in token");
                throw new UnauthorizedAccessException("Company context missing");
            }

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                _logger.LogError("User ID not found in token or invalid.");
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            }

            return userId;
        }
    }
}
