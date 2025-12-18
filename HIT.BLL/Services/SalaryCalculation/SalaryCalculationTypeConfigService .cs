using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Math;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.Common.DTOs.SalaryCalculation;
using HIT.Common.Enums.Salary;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Models;
using HIT.DAL.Models.SalaryCalculation;
using HIT.DAL.Repositories.SalaryCalculation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HIT.BLL.Services.SalaryCalculation
{
    public class SalaryCalculationTypeConfigService : ISalaryCalculationTypeConfigService
    {
        private readonly ISalaryCalculationTypeConfigRepository _repository;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeSalaryService _employeeSalaryService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IEmployeeService _employeeService;
        private readonly IShiftService _shiftService;
        private readonly IPayScheduleService _payScheduleService;
        private readonly ILogger<SalaryCalculationTypeConfigService> _logger;
       

        public SalaryCalculationTypeConfigService(
            ISalaryCalculationTypeConfigRepository repository,
                IAttendanceRepository attendanceRepository,
                IEmployeeSalaryService employeeSalaryService,

                IEmployeeService employeeService,
                IShiftService shiftService,
                IPayScheduleService payScheduleService,
             IHttpContextAccessor httpContextAccessor,
               ITokenHelper tokenHelper,
            ILogger<SalaryCalculationTypeConfigService> logger)
        {
            _repository = repository;
             _attendanceRepository = attendanceRepository;
            _employeeSalaryService = employeeSalaryService;
            _employeeService = employeeService;
            _shiftService = shiftService;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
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
        public async Task<List<SalaryCalculationTypeConfigResponseDTO>> GetByCompanyIdAsync()
        {
            try
            {
                var companyId = GetCurrentCompanyId();
                var entities = await _repository.GetByCompanyIdAsync(companyId);

                if (entities == null || !entities.Any())
                    throw new KeyNotFoundException("Salary calculation settings not configured for this company.");

                return entities.Select(e => new SalaryCalculationTypeConfigResponseDTO
                {
                    Id = e.Id,
                    CompanyId = e.CompanyId,
                    CalculationType = (SalaryCalculationType)e.CalculationType,
                    CreatedAt = e.CreatedAt,
                    CreatedBy = e.CreatedBy,
                    UpdatedAt = e.UpdatedAt,
                    UpdatedBy = e.UpdatedBy
                }).ToList();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Salary calc config not found");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching salary configuration");
                throw new Exception("Failed to load salary calculation settings. Please try again.");
            }
        }


        public async Task<SalaryCalculationTypeConfigResponseDTO> CreateOrUpdateAsync(
      SalaryCalculationTypeConfigDto dto)
        {
            try
            {
                if (dto == null)
                    throw new ArgumentException("Invalid request. Please provide configuration details.");

                if (!Enum.IsDefined(typeof(SalaryCalculationType), dto.CalculationType))
                    throw new ArgumentException("Invalid salary calculation type selected.");

                int userId = GetCurrentUserId();
                int companyId = GetCurrentCompanyId();

                // 🔒 Only ONE config allowed per company
                var existingList = await _repository.GetByCompanyIdAsync(companyId);
                var existing = existingList.FirstOrDefault();
                SalaryCalculationTypeConfig entity;

                // ---------------------------------------------------------------
                // CREATE (first time only)
                // ---------------------------------------------------------------
                if (existing == null)
                {
                    entity = new SalaryCalculationTypeConfig
                    {
                        CompanyId = companyId,
                        CalculationType = (int)dto.CalculationType,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userId
                    };

                    entity.Id = await _repository.CreateAsync(entity);
                }
                // ---------------------------------------------------------------
                // UPDATE (overwrite existing config)
                // ---------------------------------------------------------------
                else
                {
                    entity = existing;
                    entity.CalculationType = (int)dto.CalculationType;
                    entity.UpdatedAt = DateTime.UtcNow;
                    entity.UpdatedBy = userId;

                    await _repository.UpdateAsync(entity);
                }

                // ---------------------------------------------------------------
                // RESPONSE
                // ---------------------------------------------------------------
                return new SalaryCalculationTypeConfigResponseDTO
                {
                    Id = entity.Id,
                    CompanyId = entity.CompanyId,
                    CalculationType = (SalaryCalculationType)entity.CalculationType,
                    CreatedAt = entity.CreatedAt,
                    CreatedBy = entity.CreatedBy,
                    UpdatedAt = entity.UpdatedAt,
                    UpdatedBy = entity.UpdatedBy
                };
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error while saving salary calculation config.");
                throw;
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected failure while saving salary calculation config.");
                throw new Exception(
                    "Something went wrong while saving salary settings. Please try again later.");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("Invalid ID. Please provide a valid configuration ID.");

                var deleted = await _repository.DeleteAsync(id);
                if (!deleted)
                    throw new KeyNotFoundException("Configuration not found or already deleted.");

                return true;
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error during delete");
                throw;
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Delete failed - record missing");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while deleting salary calc config");
                throw new Exception("Could not delete the configuration. Please try again later.");
            }
        }

/*
        public async Task<SalaryCalculationTypeConfigResponseDTO> CreateSalaryCaltuatuinlogic(
       SalaryCalculationRequestDto dto,
       int month,
       int year)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var salaryCalculationConfigs = await GetByCompanyIdAsync();

                if (salaryCalculationConfigs == null || !salaryCalculationConfigs.Any())
                    throw new InvalidOperationException("Salary calculation settings are not configured for this company.");

                var activeCalculationTypes = salaryCalculationConfigs
                    .Select(c => c.CalculationType)
                    .ToList();

                if (!activeCalculationTypes.Contains(dto.CalculationType))
                    throw new InvalidOperationException($"The requested salary calculation type '{dto.CalculationType}' is not active for this company.");

                // Route
                if (dto.CalculationType == SalaryCalculationType.AttendanceBased)
                {
                    return await CalculateSalaryByAttendanceAsync(month, year);
                }
                else if (dto.CalculationType == SalaryCalculationType.DynamicComponentBased)
                {
                    await CalculateSalaryByComponentsAsync();
                }
                else if (dto.CalculationType == SalaryCalculationType.StandardMonthly)
                {
                    await CalculateSalaryStandardMonthlyAsync();
                }

                return salaryCalculationConfigs.First(c => c.CalculationType == dto.CalculationType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateSalaryCaltuatuinlogic");
                throw new Exception("An error occurred while processing the salary calculation logic.");
            }
        }
        private async Task<List<CalculatedSalaryResponse>> CalculateSalaryByAttendanceAsync(int month, int year)
        {
            int companyId = GetCurrentCompanyId();

            try
            {
                var attendanceList = (await _attendanceRepository.GetAllMonthlyAttendanceSummariesAsync(companyId))
                                     .Where(a => a.Month == month && a.Year == year)
                                     .ToList();

                if (!attendanceList.Any())
                {
                    _logger.LogWarning("No attendance records found for the selected month/year.");
                    throw new InvalidOperationException("No attendance records found for the selected period.");
                }

                var results = new List<CalculatedSalaryResponse>();

                foreach (var att in attendanceList)
                {
                    var empSalary = await _employeeSalaryService.GetSalaryByEmployeeId(att.EmployeeId);
                    if (empSalary == null) continue;

                    var employee = await _employeeService.GetByIdAsync(att.EmployeeId);
                    if (employee == null) continue;

                    // Get employee shift
                    var shift = await _shiftService.GetShiftByEmployeeIdAsync(employee.Id);
                    if (shift == null) throw new InvalidOperationException("Shift not configured for employee");

                    // Get pay schedule (to know working days)
                    var paySchedule = await _payScheduleService.GetByIdAsync(employee.PayScheduleId);
                    if (paySchedule == null) throw new InvalidOperationException("Pay schedule not found");

                    var shiftHours = (decimal)(shift.ShiftEnd - shift.ShiftStart).TotalHours;

                    int workingDays = att.TotalMonthDays <= 0 ? 1 : att.TotalMonthDays;

                    // Per-day rate based on pay schedule
                    decimal perDayRate = empSalary.BasicSalary / (paySchedule.OrganizationWorkingDays ?? workingDays);

                    // Per-hour OT rate
                    decimal perHourRate = perDayRate / (shiftHours == 0 ? 1 : shiftHours);

                    decimal overtimeAmount = perHourRate * (decimal)att.OTHours;

                    // Other per-day calculations remain the same
                    decimal perDayBasic = empSalary.BasicSalary / workingDays;
                    decimal perDayHRA = empSalary.HRA / workingDays;
                    decimal perDayConv = empSalary.ConveyanceAllowance / workingDays;
                    decimal perDayFixed = empSalary.FixedAllowance / workingDays;
                    decimal perDayBonus = empSalary.Bonus / workingDays;
                    decimal perDayArrears = empSalary.Arrears / workingDays;
                    decimal perDaySpecial = empSalary.SpecialAllowance / workingDays;

                    decimal presentEarnings = (perDayBasic + perDayHRA + perDayConv + perDayFixed + perDayBonus + perDayArrears + perDaySpecial)
                                              * att.PresentDays;

                    // Deductions
                    decimal perDayPF = empSalary.PFEmployee / workingDays;
                    decimal perDayESIC = empSalary.ESICEmployee / workingDays;
                    decimal perDayPT = empSalary.ProfessionalTax / workingDays;
                    decimal perDayTDS = empSalary.TDS / workingDays;
                    decimal perDayLoan = empSalary.LoanRepayment / workingDays;
                    decimal perDayOtherDed = empSalary.OtherDeductions / workingDays;

                    decimal totalDeductions = (perDayPF + perDayESIC + perDayPT + perDayTDS + perDayLoan + perDayOtherDed) * att.PresentDays;

                    decimal grossEarnings = presentEarnings + empSalary.LeaveEncashment + overtimeAmount;
                    decimal netSalary = grossEarnings - totalDeductions;

                    // Map to DTO
                    var response = new CalculatedSalaryResponse
                    {
                        EmployeeId = att.EmployeeId,
                        EmployeeCode = empSalary.EmployeeCode,
                        EmployeeName = empSalary.EmployeeName,
                        Month = month,
                        Year = year,
                        AbsentDays = att.AbsentDays,
                        TotalWorkingDays = workingDays,
                        BasicSalary = perDayBasic * att.PresentDays,
                        HRA = perDayHRA * att.PresentDays,
                        ConveyanceAllowance = perDayConv * att.PresentDays,
                        FixedAllowance = perDayFixed * att.PresentDays,
                        Bonus = perDayBonus * att.PresentDays,
                        Arrears = perDayArrears * att.PresentDays,
                        OvertimeHours = (decimal)att.OTHours,
                        OvertimeRate = perHourRate, // <-- dynamic OT rate
                        OvertimeAmount = overtimeAmount,
                        LeaveEncashment = empSalary.LeaveEncashment,
                        SpecialAllowance = perDaySpecial * att.PresentDays,
                        PFEmployee = perDayPF * att.PresentDays,
                        ESICEmployee = perDayESIC * att.PresentDays,
                        ProfessionalTax = perDayPT * att.PresentDays,
                        TDS = perDayTDS * att.PresentDays,
                        LoanRepayment = perDayLoan * att.PresentDays,
                        OtherDeductions = perDayOtherDed * att.PresentDays,
                        GrossEarnings = grossEarnings,
                        TotalDeductions = totalDeductions,
                        NetSalary = netSalary,
                        CTC = empSalary.CTC,
                        CompanyId = empSalary.CompanyId,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = empSalary.CreatedBy
                    };

                    results.Add(response);
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in attendance-based salary calculation");
                throw new Exception("Failed to calculate attendance-based salary. Please try again.");
            }
        }
        // Helper method to map DTO to your CalculatedSalary entity



        private async Task<CalculatedSalaryResponse> CalculateSalaryByComponentsAsync(
      ComponentBasedSalaryRequest request,
      int totalWorkingDays,
      int presentDays)
        {
            if ((request.SelectedComponents == null || !request.SelectedComponents.Any()) &&
                (request.OtherComponents == null || !request.OtherComponents.Any()))
                throw new InvalidOperationException("No salary components provided.");

            var earnings = new Dictionary<string, decimal>();
            var deductions = new Dictionary<string, decimal>();

            // 1️⃣ Attendance-adjust selected components
            if (request.SelectedComponents != null)
            {
                foreach (var comp in request.SelectedComponents)
                {
                    decimal adjustedValue = comp.Value / totalWorkingDays * presentDays;

                    // Earnings group
                    if (IsEarning(comp.Key))
                        earnings[comp.Key] = adjustedValue;

                    // Deductions group
                    else if (IsDeduction(comp.Key))
                        deductions[comp.Key] = adjustedValue;
                }
            }

            // 2️⃣ Non-selected components → keep full value
            if (request.OtherComponents != null)
            {
                foreach (var comp in request.OtherComponents)
                {
                    if (IsEarning(comp.Key))
                        earnings[comp.Key] = comp.Value;

                    else if (IsDeduction(comp.Key))
                        deductions[comp.Key] = comp.Value;
                }
            }

            // 3️⃣ Totals
            decimal grossEarnings = earnings.Values.Sum();
            decimal totalDeductions = deductions.Values.Sum();
            decimal netSalary = grossEarnings - totalDeductions;

            // 4️⃣ Map to response
            var response = new CalculatedSalaryResponse
            {
                GrossEarnings = grossEarnings,
                TotalDeductions = totalDeductions,
                NetSalary = netSalary,

                BasicSalary = GetValue(earnings, "Basic"),
                HRA = GetValue(earnings, "HRA"),
                ConveyanceAllowance = GetValue(earnings, "ConveyanceAllowance"),
                FixedAllowance = GetValue(earnings, "FixedAllowance"),
                Bonus = GetValue(earnings, "Bonus"),
                Arrears = GetValue(earnings, "Arrears"),
                SpecialAllowance = GetValue(earnings, "SpecialAllowance"),
                LeaveEncashment = GetValue(earnings, "LeaveEncashment"),

                PFEmployee = GetValue(deductions, "PFEmployee"),
                ESICEmployee = GetValue(deductions, "ESICEmployee"),
                ProfessionalTax = GetValue(deductions, "ProfessionalTax"),
                TDS = GetValue(deductions, "TDS"),
                LoanRepayment = GetValue(deductions, "LoanRepayment"),
                OtherDeductions = GetValue(deductions, "OtherDeductions")
            };

            return await Task.FromResult(response);
        }

        // Helpers
        private bool IsEarning(string key) =>
            new[] {
        "Basic", "HRA", "ConveyanceAllowance", "FixedAllowance", "Bonus",
        "Arrears", "SpecialAllowance", "LeaveEncashment", "OvertimeAmount"
            }.Contains(key);

        private bool IsDeduction(string key) =>
            new[] {
        "PFEmployee", "ESICEmployee", "ProfessionalTax",
        "TDS", "LoanRepayment", "OtherDeductions"
            }.Contains(key);

        private decimal GetValue(Dictionary<string, decimal> dict, string key) =>
            dict.ContainsKey(key) ? dict[key] : 0;

        private async Task<CalculatedSalaryResponse> CalculateSalaryStandardMonthlyAsync(int employeeId, int month, int year)
        {
            try
            {
                // 1️⃣ Fetch employee salary details
                var empSalary = await _employeeSalaryService.GetSalaryByEmployeeId(employeeId);
                if (empSalary == null)
                    throw new InvalidOperationException("Salary not configured for the employee.");

                // 2️⃣ Fetch attendance summary for the month
                var attendance = (await _attendanceRepository.GetAllMonthlyAttendanceSummariesAsync(empSalary.CompanyId))
                                 .FirstOrDefault(a => a.EmployeeId == employeeId && a.Month == month && a.Year == year);
                if (attendance == null)
                    throw new InvalidOperationException("Attendance not found for the selected month/year.");

                // 3️⃣ Fetch employee shift (for OT calculation)
                var shift = await _shiftService.GetShiftByEmployeeIdAsync(employeeId);
                if (shift == null)
                    throw new InvalidOperationException("Shift not configured for employee.");

                var shiftHours = (decimal)(shift.ShiftEnd - shift.ShiftStart).TotalHours;
                var totalWorkingDays = attendance.TotalMonthDays <= 0 ? 1 : attendance.TotalMonthDays;

                // 4️⃣ Calculate per-day rates for all salary components
                decimal perDayBasic = empSalary.BasicSalary / totalWorkingDays;
                decimal perDayHRA = empSalary.HRA / totalWorkingDays;
                decimal perDayConv = empSalary.ConveyanceAllowance / totalWorkingDays;
                decimal perDayFixed = empSalary.FixedAllowance / totalWorkingDays;
                decimal perDayBonus = empSalary.Bonus / totalWorkingDays;
                decimal perDayArrears = empSalary.Arrears / totalWorkingDays;
                decimal perDaySpecial = empSalary.SpecialAllowance / totalWorkingDays;

                // 5️⃣ Earnings based on attendance
                decimal basicEarnings = perDayBasic * attendance.PresentDays;
                decimal hraEarnings = perDayHRA * attendance.PresentDays;
                decimal convEarnings = perDayConv * attendance.PresentDays;
                decimal fixedEarnings = perDayFixed * attendance.PresentDays;
                decimal bonusEarnings = perDayBonus * attendance.PresentDays;
                decimal arrearsEarnings = perDayArrears * attendance.PresentDays;
                decimal specialEarnings = perDaySpecial * attendance.PresentDays;

                decimal grossEarningsWithoutOT = basicEarnings + hraEarnings + convEarnings + fixedEarnings +
                                                 bonusEarnings + arrearsEarnings + specialEarnings + empSalary.LeaveEncashment;

                // 6️⃣ Calculate OT
                decimal perDayRate = empSalary.BasicSalary / totalWorkingDays;
                decimal perHourRate = shiftHours == 0 ? perDayRate : perDayRate / shiftHours;
                decimal overtimeAmount = perHourRate * (decimal)attendance.OTHours;

                decimal grossEarnings = grossEarningsWithoutOT + overtimeAmount;

                // 7️⃣ Calculate deductions
                decimal perDayPF = empSalary.PFEmployee / totalWorkingDays;
                decimal perDayESIC = empSalary.ESICEmployee / totalWorkingDays;
                decimal perDayPT = empSalary.ProfessionalTax / totalWorkingDays;
                decimal perDayTDS = empSalary.TDS / totalWorkingDays;
                decimal perDayLoan = empSalary.LoanRepayment / totalWorkingDays;
                decimal perDayOtherDed = empSalary.OtherDeductions / totalWorkingDays;

                decimal totalDeductions = (perDayPF + perDayESIC + perDayPT + perDayTDS + perDayLoan + perDayOtherDed)
                                          * attendance.PresentDays;

                decimal netSalary = grossEarnings - totalDeductions;

                // 8️⃣ Map to response DTO
                var response = new CalculatedSalaryResponse
                {
                    EmployeeId = employeeId,
                    EmployeeCode = empSalary.EmployeeCode,
                    EmployeeName = empSalary.EmployeeName,
                    Month = month,
                    Year = year,
                    TotalWorkingDays = totalWorkingDays,
                    AbsentDays = attendance.AbsentDays,
                    BasicSalary = basicEarnings,
                    HRA = hraEarnings,
                    ConveyanceAllowance = convEarnings,
                    FixedAllowance = fixedEarnings,
                    Bonus = bonusEarnings,
                    Arrears = arrearsEarnings,
                    SpecialAllowance = specialEarnings,
                    LeaveEncashment = empSalary.LeaveEncashment,
                    OvertimeHours = (decimal)attendance.OTHours,
                    OvertimeRate = perHourRate,
                    OvertimeAmount = overtimeAmount,
                    PFEmployee = perDayPF * attendance.PresentDays,
                    ESICEmployee = perDayESIC * attendance.PresentDays,
                    ProfessionalTax = perDayPT * attendance.PresentDays,
                    TDS = perDayTDS * attendance.PresentDays,
                    LoanRepayment = perDayLoan * attendance.PresentDays,
                    OtherDeductions = perDayOtherDed * attendance.PresentDays,
                    GrossEarnings = grossEarnings,
                    TotalDeductions = totalDeductions,
                    NetSalary = netSalary,
                    CTC = empSalary.CTC,
                    CompanyId = empSalary.CompanyId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = empSalary.CreatedBy
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Standard Monthly salary calculation");
                throw new Exception("Failed to calculate standard monthly salary. Please try again.");
            }
        }
*/
    }
}
