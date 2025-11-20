using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.AdvancePay; // ✅ ADD THIS
using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.BLL.Interfaces.Salary;
using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.BLL.Services.AttendanceCalculation;
using HIT.Common.DTOs.Policy.LatePolicy;
using HIT.Common.DTOs.Salary;
using HIT.Common.DTOs.SalaryCalculation;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Interfaces.StatusMaster;
using HIT.DAL.Models;
using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using HIT.DAL.Models.SalaryCalculation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.SalaryCalculation
{
    public class CalculatedSalaryService : ICalculatedSalaryService
    {
        private readonly ICalculatedSalaryRepository _calculatedSalaryRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IAttendanceRecordService _attendanceRecordService;
        private readonly ISalaryService _salaryService;
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeSalaryService _employeeSalaryService;
        private readonly ISalaryRepository _salaryRepository;
        private readonly IStatusMasterRespository _statusMasterRepository;
        private readonly IShiftService _shiftService;
        private readonly ILogger<CalculatedSalaryService> _logger;
        private readonly IPayScheduleRepository _payScheduleRepository;
        private readonly IOTRateSlabMasterService _otRateSlabService;
        private readonly IOTCalculationRepository _Otrepository;
        private readonly IAdvancePaymenService _advancePaymentService; // ✅ ADD THIS
        private readonly ILatePolicyService _latePolicyService;
        private readonly IAttendancePolicyService _attendancePolicyService;

        public CalculatedSalaryService(
            ICalculatedSalaryRepository calculatedSalaryRepository,
            IHttpContextAccessor httpContextAccessor,
            IOTCalculationRepository OTrepository,
            ITokenHelper tokenHelper,
            ISalaryService salaryService,
            IEmployeeService employeeService,
            IEmployeeSalaryService employeeSalaryService,
            IAttendanceRecordService attendanceRecordService,
            IShiftService shiftService,
            ISalaryRepository salaryRepository,
            ILatePolicyService latePolicyService,
            IAttendancePolicyService attendancePolicyService,
            IStatusMasterRespository statusMasterRepository,
            ILogger<CalculatedSalaryService> logger,
            IPayScheduleRepository payScheduleRepository,
            IOTRateSlabMasterService otRateSlabService,
            IAdvancePaymenService advancePaymentService) // ✅ ADD THIS
        {
            _calculatedSalaryRepository = calculatedSalaryRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _salaryService = salaryService;
            _employeeService = employeeService;
            _employeeSalaryService = employeeSalaryService;
            _salaryRepository = salaryRepository;
            _shiftService=shiftService;
            _statusMasterRepository = statusMasterRepository;
            _latePolicyService = latePolicyService;
            _attendancePolicyService = attendancePolicyService;
            _logger = logger;
            _attendanceRecordService = attendanceRecordService;
            _payScheduleRepository = payScheduleRepository;
            _otRateSlabService = otRateSlabService;
            _Otrepository = OTrepository;
            _advancePaymentService = advancePaymentService; // ✅ ADD THIS
        }

        private async Task<int> GetStatusIdAsync(int companyId, string statusName)
        {
            var statuses = await _statusMasterRepository.GetAllStatusesAsync(companyId);
            var status = statuses.FirstOrDefault(s =>
                s.StatusName.Equals(statusName, StringComparison.OrdinalIgnoreCase));

            if (status == null)
                throw new InvalidOperationException($"Status '{statusName}' not found for company {companyId}.");

            return status.StatusId;
        }

        public async Task<List<CalculatedSalaryResponse>> GetCalculatedSalaryByEmployeeIdAsync(int employeeId)
        {
            int companyId = GetCurrentCompanyId();
            var salaries = await _calculatedSalaryRepository.GetCalculatedSalaryByEmployeeIdAsync(employeeId, companyId);
            return salaries.Select(s => new CalculatedSalaryResponse
            {
                CalculatedSalaryId = s.CalculatedSalaryId,
                EmployeeId = s.EmployeeId,
                EmployeeCode = s.EmployeeCode,
                EmployeeName = s.EmployeeName,
                CompanyId = s.CompanyId,
                Month = s.Month,
                Year = s.Year,
                TotalWorkingDays = s.TotalWorkingDays,
                AbsentDays = s.AbsentDays,
                OvertimeHours = s.OvertimeHours,
                OvertimeRate = s.OvertimeRate,
                OvertimeAmount = s.OvertimeAmount,
                BasicSalary = s.BasicSalary,
                HRA = s.HRA,
                ConveyanceAllowance = s.ConveyanceAllowance,
                FixedAllowance = s.FixedAllowance,
                Bonus = s.Bonus,
                Arrears = s.Arrears,
                LeaveEncashment = s.LeaveEncashment,
                SpecialAllowance = s.SpecialAllowance,
                GrossEarnings = s.GrossEarnings,
                PFEmployee = s.PFEmployee,
                ESICEmployee = s.ESICEmployee,
                ProfessionalTax = s.ProfessionalTax,
                TDS = s.TDS,
                LoanRepayment = s.LoanRepayment,
                OtherDeductions = s.OtherDeductions,
                TotalDeductions = s.TotalDeductions,
                NetSalary = s.NetSalary,
                CTC = s.CTC,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt,
                CreatedBy = s.CreatedBy,
                UpdatedBy = s.UpdatedBy
            }).ToList();
        }

        public async Task<CalculatedSalaryResponse> GenereateSalaryEmployee(CalculatedSalaryRequest request)
        {
            using var scope = _logger.BeginScope("SalaryGeneration|EmpId:{EmployeeId}|Month:{Month}|Year:{Year}",
                request.EmployeeId, request.Month, request.Year);

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                _logger.LogInformation("🔹 Starting salary generation for EmployeeId={EmployeeId}", request.EmployeeId);

                // 1️⃣ Fetch Employee
                var employee = await _employeeService.GetByIdAsync(request.EmployeeId);
                if (employee == null)
                {
                    _logger.LogError("❌ Employee not found for Id={EmployeeId}", request.EmployeeId);
                    throw new InvalidOperationException($"Employee not found (Id: {request.EmployeeId})");
                }

                // 2️⃣ Fetch Salary Details
                var salary = await _employeeSalaryService.GetSalaryByEmployeeId(employee.Id);
                if (salary == null)
                {
                    _logger.LogError("❌ Salary details not found for EmployeeId={EmployeeId}", employee.Id);
                    throw new InvalidOperationException("Salary details not found for employee.");
                }
                int month = request.Month;
                int year = request.Year;


                // 3️⃣ Fetch Attendance (already calculated with deductions, OT, etc.)
                var attendance = await _attendanceRecordService.GetAttendanceRecordsForEmployeeMonthAsync(employee.Id, month, year);

                if (attendance == null || !attendance.Any())
                {
                    _logger.LogError("❌ Attendance records not found for EmployeeId={EmployeeId} | Month={Month} | Year={Year}", employee.Id, month, year);
                    throw new InvalidOperationException("Attendance records not found for employee.");
                }

                // ✅ Attendance is now ready for further processing
                _logger.LogInformation("Fetched {Count} attendance records for EmployeeId={EmployeeId} | Month={Month} | Year={Year}", attendance.Count, employee.Id, month, year);

                // 4️⃣ Fetch PaySchedule
                var paySchedule = await _payScheduleRepository.GetByIdAsync(employee.PayScheduleId);
                if (paySchedule == null)
                {
                    _logger.LogError("❌ PaySchedule not found for EmployeeId={EmployeeId}, PayScheduleId={PayScheduleId}", employee.Id, employee.PayScheduleId);
                    throw new InvalidOperationException("Pay schedule not found for employee.");
                }

                // 5️⃣ Determine working days
                List<string> workDays = null;
                int totalWorkingDays = paySchedule.OrganizationWorkingDays ?? 0;

                if (totalWorkingDays == 0 && paySchedule.WorkWeekDays != null && paySchedule.WorkWeekDays.Any(d => !string.IsNullOrWhiteSpace(d)))
                {
                    workDays = paySchedule.WorkWeekDays
                        .Where(d => !string.IsNullOrWhiteSpace(d))
                        .Select(d => d.ToUpper())
                        .ToList();

                    totalWorkingDays = Enumerable.Range(1, DateTime.DaysInMonth(request.Year, request.Month))
                        .Select(d => new DateTime(request.Year, request.Month, d))
                        .Count(d => workDays.Contains(d.DayOfWeek.ToString().Substring(0, 3).ToUpper()));
                }

                if (totalWorkingDays == 0)
                {
                    workDays = new List<string> { "MON", "TUE", "WED", "THU", "FRI" };
                    totalWorkingDays = Enumerable.Range(1, DateTime.DaysInMonth(request.Year, request.Month))
                        .Select(d => new DateTime(request.Year, request.Month, d))
                        .Count(d => workDays.Contains(d.DayOfWeek.ToString().Substring(0, 3).ToUpper()));
                }

                _logger.LogInformation("📅 TotalWorkingDays={TotalWorkingDays} for EmployeeId={EmployeeId}", totalWorkingDays, employee.Id);
                double daysPresent = 0;

                // 6️⃣ Compute days present and attendance deductions
                foreach (var record in attendance)
                {
                    // Get employee shift for that day
                    var shift = await _shiftService.GetShiftByEmployeeIdAsync(record.EmployeeId);

                    double shiftHours = 8; // default fallback if shift is null

                    if (shift != null)
                    {
                        // ShiftStart and ShiftEnd are non-nullable, subtract directly
                        shiftHours = (shift.ShiftEnd - shift.ShiftStart).TotalHours;

                        // safety fallback in case of weird data
                        if (shiftHours <= 0) shiftHours = 8;
                    }

                    double hoursWorked = record.TotalHoursWorked ?? 0;
                    daysPresent += hoursWorked / shiftHours;
                }
                int absentDays = totalWorkingDays - (int)daysPresent;
                decimal attendanceDeductions = (decimal)attendance.Sum(d => d.DeductionAmount ?? 0);

                _logger.LogInformation(
                    "✅ DaysPresent={DaysPresent}, AbsentDays={AbsentDays}, AttendanceDeductions={AttendanceDeductions}",
                    daysPresent, absentDays, attendanceDeductions
                );
                _logger.LogInformation("✅ DaysPresent={DaysPresent}, AbsentDays={AbsentDays}, AttendanceDeductions={AttendanceDeductions}",
                    daysPresent, absentDays, attendanceDeductions);

                // 7️⃣ Compute earnings
                decimal dailyBasic = totalWorkingDays > 0 ? salary.BasicSalary / totalWorkingDays : 0;
                decimal dailyHRA = totalWorkingDays > 0 ? salary.HRA / totalWorkingDays : 0;
                decimal dailyConveyance = totalWorkingDays > 0 ? salary.ConveyanceAllowance / totalWorkingDays : 0;
                decimal dailyFixed = totalWorkingDays > 0 ? salary.FixedAllowance / totalWorkingDays : 0;
                decimal dailyLeaveEncashment = totalWorkingDays > 0 ? salary.LeaveEncashment / totalWorkingDays : 0;
                decimal dailySpecialAllowance = totalWorkingDays > 0 ? salary.SpecialAllowance / totalWorkingDays : 0;

                decimal earnedBasic = dailyBasic * (decimal)daysPresent;
                decimal earnedHRA = dailyHRA * (decimal)daysPresent;
                decimal earnedConveyance = dailyConveyance * (decimal)daysPresent;
                decimal earnedFixed = dailyFixed * (decimal)daysPresent;
                decimal earnedLeaveEncashment = dailyLeaveEncashment * (decimal)daysPresent;
                decimal earnedSpecialAllowance = dailySpecialAllowance * (decimal)daysPresent;

                // 8️⃣ Overtime
                var otRecords = await _Otrepository.GetOTCalculationsByEmployeeAndMonthAsync(employee.Id, request.Month, request.Year, companyId);
                decimal earnedOT = otRecords?.Sum(o => o.OTAmount) ?? 0;
                decimal otHours = otRecords?.Sum(o => o.OTHours) ?? 0;

                _logger.LogInformation("⏱️ Overtime: Hours={OTHours}, Amount={OTAmount}", otHours, earnedOT);

                decimal grossEarnings = earnedBasic + earnedHRA + earnedConveyance + earnedFixed +
                                        salary.Bonus + salary.Arrears + earnedOT +
                                        earnedLeaveEncashment + earnedSpecialAllowance;

                _logger.LogInformation("📊 GrossEarnings={GrossEarnings}", grossEarnings);

                // 9️⃣ Deductions
                decimal loanRepayment = await _advancePaymentService.GetMonthlyLoanDeductionAsync(employee.Id, companyId, request.Month, request.Year);
                decimal totalDeductions = salary.PFEmployee + salary.ESICEmployee + salary.ProfessionalTax +
                                          salary.TDS + loanRepayment + salary.OtherDeductions +
                                          attendanceDeductions;

                decimal netSalary = grossEarnings - totalDeductions;
                _logger.LogInformation("🧾 TotalDeductions={TotalDeductions}, NetSalary={NetSalary}", totalDeductions, netSalary);

                // 10️⃣ Save / update salary record
                var monthlySalary = await _calculatedSalaryRepository.GetByEmployeeMonthYearAsync(employee.Id, request.Month, request.Year, companyId);
                var newSalary = new HIT.DAL.Models.SalaryCalculation.CalculatedSalary
                {
                    EmployeeId = employee.Id,
                    EmployeeCode=employee.EmployeeCode,
                    EmployeeName=employee.FullName,
                    Month = request.Month,
                    Year = request.Year,
                    TotalWorkingDays = totalWorkingDays,
                    AbsentDays = absentDays,
                    BasicSalary = earnedBasic,
                    HRA = earnedHRA,
                    ConveyanceAllowance = earnedConveyance,
                    FixedAllowance = earnedFixed,
                    LeaveEncashment = earnedLeaveEncashment,
                    SpecialAllowance = earnedSpecialAllowance,
                    Bonus = salary.Bonus,
                    Arrears = salary.Arrears,
                    OvertimeHours = otHours,
                    OvertimeAmount = earnedOT,
                    PFEmployee = salary.PFEmployee,
                    ESICEmployee = salary.ESICEmployee,
                    ProfessionalTax = salary.ProfessionalTax,
                    TDS = salary.TDS,
                    LoanRepayment = loanRepayment,
                    OtherDeductions = salary.OtherDeductions + attendanceDeductions,
                    GrossEarnings = grossEarnings,
                    TotalDeductions = totalDeductions,
                    NetSalary = netSalary,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId,
                    CompanyId = companyId,
                    CTC= salary.CTC
                };

                // Save to DB
                await _calculatedSalaryRepository.CreateCalculatedSalaryAsync(newSalary);

                // Now map and return
                return MapToResponse(newSalary, salary.CTC);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Salary generation failed for EmployeeId={EmployeeId}, Month={Month}, Year={Year}",
                    request.EmployeeId, request.Month, request.Year);
                throw;
            }
        }



        // Helper to map model to response
        private CalculatedSalaryResponse MapToResponse(HIT.DAL.Models.SalaryCalculation.CalculatedSalary data, decimal ctc)
        {
            return new CalculatedSalaryResponse
            {
                CalculatedSalaryId = data.CalculatedSalaryId,
                EmployeeId = data.EmployeeId,
                EmployeeCode = data.EmployeeCode,
                EmployeeName = data.EmployeeName,
                CompanyId = data.CompanyId,
                Month = data.Month,
                Year = data.Year,
                AbsentDays = data.AbsentDays,
                TotalWorkingDays = data.TotalWorkingDays,
                BasicSalary = data.BasicSalary,
                HRA = data.HRA,
                ConveyanceAllowance = data.ConveyanceAllowance,
                FixedAllowance = data.FixedAllowance,
                Bonus = data.Bonus,
                Arrears = data.Arrears,
                OvertimeHours = data.OvertimeHours,
                OvertimeRate = data.OvertimeRate,
                OvertimeAmount = data.OvertimeAmount,
                LeaveEncashment = data.LeaveEncashment,
                SpecialAllowance = data.SpecialAllowance,
                PFEmployee = data.PFEmployee,
                ESICEmployee = data.ESICEmployee,
                ProfessionalTax = data.ProfessionalTax,
                TDS = data.TDS,
                LoanRepayment = data.LoanRepayment,
                OtherDeductions = data.OtherDeductions,
                GrossEarnings = data.GrossEarnings,
                TotalDeductions = data.TotalDeductions,
                NetSalary = data.NetSalary,
                CTC = ctc,
                CreatedAt = data.CreatedAt,
                UpdatedAt = data.UpdatedAt,
                CreatedBy = data.CreatedBy,
                UpdatedBy = data.UpdatedBy
            };
        }


        private int GetWorkingDaysInMonth(int year, int month)
        {
            int totalDays = DateTime.DaysInMonth(year, month);
            int workingDays = 0;
            for (int day = 1; day <= totalDays; day++)
            {
                var date = new DateTime(year, month, day);
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    workingDays++;
            }
            return workingDays;
        }

        public async Task<List<CalculatedSalaryResponse>> GetAllCalculatedSalariesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var salaryEntities = await _calculatedSalaryRepository.GetAllCalculatedSalariesAsync(companyId);

                return salaryEntities.Select(s => new CalculatedSalaryResponse
                {
                    CalculatedSalaryId = s.CalculatedSalaryId,
                    EmployeeId = s.EmployeeId,
                    EmployeeCode = s.EmployeeCode,
                    EmployeeName = s.EmployeeName,
                    CompanyId = s.CompanyId,
                    Month = s.Month,
                    Year = s.Year,
                    TotalWorkingDays = s.TotalWorkingDays,
                    AbsentDays = s.AbsentDays,
                    OvertimeHours = s.OvertimeHours,
                    OvertimeRate = s.OvertimeRate,
                    OvertimeAmount = s.OvertimeAmount,
                    BasicSalary = s.BasicSalary,
                    HRA = s.HRA,
                    ConveyanceAllowance = s.ConveyanceAllowance,
                    FixedAllowance = s.FixedAllowance,
                    Bonus = s.Bonus,
                    Arrears = s.Arrears,
                    LeaveEncashment = s.LeaveEncashment,
                    SpecialAllowance = s.SpecialAllowance,
                    GrossEarnings = s.GrossEarnings,
                    PFEmployee = s.PFEmployee,
                    ESICEmployee = s.ESICEmployee,
                    ProfessionalTax = s.ProfessionalTax,
                    TDS = s.TDS,
                    LoanRepayment = s.LoanRepayment,
                    OtherDeductions = s.OtherDeductions,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    CTC = s.CTC,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    CreatedBy = s.CreatedBy,
                    UpdatedBy = s.UpdatedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllCalculatedSalariesAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<CalculatedSalaryResponse?> GetCalculatedSalaryByIdAsync(int calculatedSalaryId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var salaryEntity = await _calculatedSalaryRepository.GetCalculatedSalaryByIdAsync(calculatedSalaryId, companyId);

                if (salaryEntity == null)
                    return null;

                return new CalculatedSalaryResponse
                {
                    CalculatedSalaryId = salaryEntity.CalculatedSalaryId,
                    EmployeeId = salaryEntity.EmployeeId,
                    EmployeeCode = salaryEntity.EmployeeCode,
                    EmployeeName = salaryEntity.EmployeeName,
                    CompanyId = salaryEntity.CompanyId,
                    Month = salaryEntity.Month,
                    Year = salaryEntity.Year,
                    TotalWorkingDays = salaryEntity.TotalWorkingDays,
                    AbsentDays = salaryEntity.AbsentDays,
                    OvertimeHours = salaryEntity.OvertimeHours,
                    OvertimeRate = salaryEntity.OvertimeRate,
                    OvertimeAmount = salaryEntity.OvertimeAmount,
                    BasicSalary = salaryEntity.BasicSalary,
                    HRA = salaryEntity.HRA,
                    ConveyanceAllowance = salaryEntity.ConveyanceAllowance,
                    FixedAllowance = salaryEntity.FixedAllowance,
                    Bonus = salaryEntity.Bonus,
                    Arrears = salaryEntity.Arrears,
                    LeaveEncashment = salaryEntity.LeaveEncashment,
                    SpecialAllowance = salaryEntity.SpecialAllowance,
                    GrossEarnings = salaryEntity.GrossEarnings,
                    PFEmployee = salaryEntity.PFEmployee,
                    ESICEmployee = salaryEntity.ESICEmployee,
                    ProfessionalTax = salaryEntity.ProfessionalTax,
                    TDS = salaryEntity.TDS,
                    LoanRepayment = salaryEntity.LoanRepayment,
                    OtherDeductions = salaryEntity.OtherDeductions,
                    TotalDeductions = salaryEntity.TotalDeductions,
                    NetSalary = salaryEntity.NetSalary,
                    CTC = salaryEntity.CTC,
                    CreatedAt = salaryEntity.CreatedAt,
                    UpdatedAt = salaryEntity.UpdatedAt,
                    CreatedBy = salaryEntity.CreatedBy,
                    UpdatedBy = salaryEntity.UpdatedBy
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetCalculatedSalaryByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<CalculatedSalaryResponse>> GenerateOrUpdateSalaryForAllEmployees(int month, int year)
        {
            using var scope = _logger.BeginScope("BulkSalaryGeneration|Month:{Month}|Year:{Year}", month, year);

            try
            {
                int companyId = GetCurrentCompanyId();
                int statusId = await GetStatusIdAsync(companyId, "Processed");
                int userId = GetCurrentUserId();

                _logger.LogInformation("🚀 Starting bulk salary generation/update for CompanyId={CompanyId}, Month={Month}, Year={Year}", companyId, month, year);

                var employees = await _employeeService.GetAllAsync();
                if (employees == null || !employees.Any())
                {
                    _logger.LogWarning("No employees found for company {CompanyId}", companyId);
                    return new List<CalculatedSalaryResponse>();
                }

                var calculatedSalaries = new List<CalculatedSalary>();
                var responses = new List<CalculatedSalaryResponse>();

                var existingSalaries = (await _calculatedSalaryRepository.GetAllCalculatedSalariesAsync(companyId))
                    .Where(s => s.Month == month && s.Year == year)
                    .ToDictionary(s => s.EmployeeId, s => s);

                foreach (var employee in employees)
                {
                    try
                    {
                        var salary = await _employeeSalaryService.GetSalaryByEmployeeId(employee.Id);
                        if (salary == null) continue;

                        var attendance = await _attendanceRecordService.GetAttendanceRecordsForEmployeeMonthAsync(employee.Id, month, year);

                        var paySchedule = await _payScheduleRepository.GetByNameAsync("PaySchedule", companyId);
                        int totalWorkingDays = (paySchedule?.WorkWeekDays?.Any(d => !string.IsNullOrWhiteSpace(d)) ?? false)
                            ? Enumerable.Range(1, DateTime.DaysInMonth(year, month))
                                .Select(day => new DateTime(year, month, day))
                                .Count(d => paySchedule.WorkWeekDays.Contains(d.DayOfWeek.ToString().Substring(0, 3).ToUpper()))
                            : (int)(paySchedule?.OrganizationWorkingDays > 0 ? paySchedule.OrganizationWorkingDays : DateTime.DaysInMonth(year, month));

                        double totalDaysPresent = 0;

                        foreach (var record in attendance)
                        {
                            try
                            {
                                var shift = await _shiftService.GetShiftByEmployeeIdAsync(record.EmployeeId);
                                double shiftHours = (shift != null && (shift.ShiftEnd - shift.ShiftStart).TotalHours > 0)
                                    ? (shift.ShiftEnd - shift.ShiftStart).TotalHours
                                    : 8;

                                double hoursWorked = record.TotalHoursWorked ?? 0;
                                totalDaysPresent += hoursWorked / shiftHours;
                            }
                            catch (Exception exShift)
                            {
                                _logger.LogError(exShift, "Failed to process shift for EmployeeId={EmployeeId} on a day", employee.Id);
                            }
                        }

                        int absentDays = totalWorkingDays - (int)Math.Round(totalDaysPresent, MidpointRounding.AwayFromZero);
                        decimal attendanceDeductions = (decimal)attendance.Sum(d => d.DeductionAmount);

                        decimal dailyBasic = salary.BasicSalary / totalWorkingDays;
                        decimal dailyHRA = salary.HRA / totalWorkingDays;
                        decimal dailyConveyance = salary.ConveyanceAllowance / totalWorkingDays;
                        decimal dailyFixed = salary.FixedAllowance / totalWorkingDays;
                        decimal dailyLeaveEncashment = salary.LeaveEncashment / totalWorkingDays;
                        decimal dailySpecialAllowance = salary.SpecialAllowance / totalWorkingDays;

                        decimal earnedBasic = dailyBasic * (decimal)totalDaysPresent;
                        decimal earnedHRA = dailyHRA * (decimal)totalDaysPresent;
                        decimal earnedConveyance = dailyConveyance * (decimal)totalDaysPresent;
                        decimal earnedFixed = dailyFixed * (decimal)totalDaysPresent;
                        decimal earnedLeaveEncashment = dailyLeaveEncashment * (decimal)totalDaysPresent;
                        decimal earnedSpecialAllowance = dailySpecialAllowance * (decimal)totalDaysPresent;

                        var otRecords = await _Otrepository.GetOTCalculationsByEmployeeAndMonthAsync(employee.Id, month, year, companyId);
                        decimal earnedOT = otRecords?.Sum(o => o.OTAmount) ?? 0m;
                        decimal otHours = otRecords?.Sum(o => o.OTHours) ?? 0m;

                        decimal grossEarnings = earnedBasic + earnedHRA + earnedConveyance + earnedFixed +
                                                salary.Bonus + salary.Arrears + earnedOT +
                                                earnedLeaveEncashment + earnedSpecialAllowance;

                        decimal loanRepayment = await _advancePaymentService.GetMonthlyLoanDeductionAsync(employee.Id, companyId, month, year);
                        decimal totalDeductions = salary.PFEmployee + salary.ESICEmployee + salary.ProfessionalTax +
                                                  salary.TDS + loanRepayment + salary.OtherDeductions + attendanceDeductions;

                        decimal netSalary = grossEarnings - totalDeductions;

                        var calculatedSalary = new CalculatedSalary
                        {
                            EmployeeId = employee.Id,
                            EmployeeCode = employee.EmployeeCode,
                            EmployeeName = employee.FullName,
                            CompanyId = companyId,
                            Month = month,
                            Year = year,
                            BasicSalary = earnedBasic,
                            HRA = earnedHRA,
                            ConveyanceAllowance = earnedConveyance,
                            FixedAllowance = earnedFixed,
                            Bonus = salary.Bonus,
                            Arrears = salary.Arrears,
                            OvertimeHours = otHours,
                            OvertimeRate = salary.OvertimeRate,
                            OvertimeAmount = earnedOT,
                            LeaveEncashment = earnedLeaveEncashment,
                            SpecialAllowance = earnedSpecialAllowance,
                            PFEmployee = salary.PFEmployee,
                            ESICEmployee = salary.ESICEmployee,
                            ProfessionalTax = salary.ProfessionalTax,
                            TDS = salary.TDS,
                            LoanRepayment = loanRepayment,
                            OtherDeductions = salary.OtherDeductions + attendanceDeductions,
                            AbsentDays = absentDays,
                            TotalWorkingDays = totalWorkingDays,
                            GrossEarnings = grossEarnings,
                            TotalDeductions = totalDeductions,
                            NetSalary = netSalary,
                            StatusId = statusId,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = userId
                        };

                        if (existingSalaries.TryGetValue(employee.Id, out var existing))
                        {
                            calculatedSalary.CalculatedSalaryId = existing.CalculatedSalaryId;
                            calculatedSalary.UpdatedAt = DateTime.UtcNow;
                            calculatedSalary.UpdatedBy = userId;
                        }

                        calculatedSalaries.Add(calculatedSalary);

                        responses.Add(new CalculatedSalaryResponse
                        {
                            EmployeeId = employee.Id,
                            EmployeeCode = employee.EmployeeCode,
                            EmployeeName = employee.FullName,
                            CompanyId = companyId,
                            Month = month,
                            Year = year,
                            AbsentDays = absentDays,
                            TotalWorkingDays = totalWorkingDays,
                            BasicSalary = earnedBasic,
                            HRA = earnedHRA,
                            ConveyanceAllowance = earnedConveyance,
                            FixedAllowance = earnedFixed,
                            Bonus = salary.Bonus,
                            Arrears = salary.Arrears,
                            OvertimeHours = otHours,
                            OvertimeRate = salary.OvertimeRate,
                            OvertimeAmount = earnedOT,
                            LeaveEncashment = earnedLeaveEncashment,
                            SpecialAllowance = earnedSpecialAllowance,
                            PFEmployee = salary.PFEmployee,
                            ESICEmployee = salary.ESICEmployee,
                            ProfessionalTax = salary.ProfessionalTax,
                            TDS = salary.TDS,
                            LoanRepayment = loanRepayment,
                            OtherDeductions = salary.OtherDeductions + attendanceDeductions,
                            GrossEarnings = grossEarnings,
                            TotalDeductions = totalDeductions,
                            NetSalary = netSalary
                        });
                    }
                    catch (Exception exEmp)
                    {
                        _logger.LogError(exEmp, "Failed to generate/update salary for EmployeeId={EmployeeId}", employee.Id);
                    }
                }

                await _calculatedSalaryRepository.BulkInsertOrUpdateAsync(calculatedSalaries);

                _logger.LogInformation("🎯 Bulk salary generation/update completed for {Count} employees", calculatedSalaries.Count);
                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during bulk salary generation/update.");
                return new List<CalculatedSalaryResponse>();
            }
        }



        public async Task<bool> UpdateEmployeeESIC(int calculatedSalaryId, decimal esicAmount)
        {
            int userId = GetCurrentUserId();
            int affected = await _calculatedSalaryRepository.UpdateESICEmployeeAsync(calculatedSalaryId, esicAmount, userId);
            return affected > 0;
        }

        public async Task<bool> UpdateEmployeePF(int calculatedSalaryId, decimal pfAmount)
        {
            try
            {
                int userId = GetCurrentUserId();
                var companyId = GetCurrentCompanyId();

                var salary = await _calculatedSalaryRepository.GetCalculatedSalaryByIdAsync(calculatedSalaryId, companyId);
                if (salary == null)
                {
                    Console.WriteLine($"[UpdateEmployeePF] No CalculatedSalary record found for id={calculatedSalaryId} and companyId={companyId}.");
                    return false;
                }

                salary.PFEmployee = pfAmount;
                salary.TotalDeductions += pfAmount;
                salary.NetSalary = salary.GrossEarnings - salary.TotalDeductions;

                int affected = await _calculatedSalaryRepository.UpdatePFEmployeeAsync(
                    salary.CalculatedSalaryId, pfAmount, salary.TotalDeductions, salary.NetSalary, userId);

                if (affected == 0)
                    Console.WriteLine($"[UpdateEmployeePF] Update query affected 0 rows for CalculatedSalaryId={calculatedSalaryId}.");

                return affected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateEmployeePF] ERROR for CalculatedSalaryId={calculatedSalaryId}: {ex.Message}");
                throw new Exception($"Failed to update PF for CalculatedSalaryId={calculatedSalaryId}: {ex.Message}", ex);
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing.");
            return companyId.Value;
        }
    }
}
