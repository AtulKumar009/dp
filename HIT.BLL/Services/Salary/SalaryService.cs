using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.Salary;
using HIT.BLL.Interfaces.StatusMaster;
using HIT.BLL.Services.SalaryCalculation;
using HIT.Common.DTOs.Salary;
using HIT.Common.DTOs.SalaryCalculation;
using HIT.Common.DTOs.StatusMaster;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Salary
{
    public class SalaryService : ISalaryService
    {
        private readonly ISalaryRepository _salaryRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IOrgComponentConfigRepository _configRepo;
        private readonly ILogger<SalaryService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IStatusMasterService _statusMasterService;



        public SalaryService(
            ISalaryRepository salaryRepository,
            IHttpContextAccessor httpContextAccessor,
            ILogger<SalaryService> logger,
            IStatusMasterService statusMasterService,
            ITokenHelper tokenHelper,
            IEmployeeRepository employeeRepository, 
            IOrgComponentConfigRepository configRepo)
        {
            _salaryRepository = salaryRepository;
            _employeeRepository = employeeRepository;
            _configRepo = configRepo;
            _statusMasterService = statusMasterService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }
       

       

        public async Task<SalaryDetailsResponseDto> CreateSalaryAsync(SalaryDetailsRequestDto request)
        {
            Console.WriteLine($"[DEBUG][CreateSalaryAsync] Entering method with EmployeeId={request.EmployeeId}, Month={request.Month}, Year={request.Year}");
            try
            {
                int companyId = GetCurrentCompanyId();
                Console.WriteLine($"[DEBUG][CreateSalaryAsync] Current CompanyId={companyId}");

                var result = await CreateOrUpdateSalaryAsync(request);
                Console.WriteLine($"[DEBUG][CreateSalaryAsync] Salary created successfully for EmployeeId={request.EmployeeId}, SalaryId={result.SalaryId}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR][CreateSalaryAsync] {ex}");
                throw;
            }
        }

        public async Task<SalaryDetailsResponseDto> UpdateSalaryAsync(SalaryDetailsRequestDto request)
        {
            try
            {
                return await CreateOrUpdateSalaryAsync(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateSalaryAsync] ERROR: {ex.Message}");
                throw new Exception("Failed to update salary.", ex);
            }
        }

        public async Task<SalaryDetailsResponseDto> CreateOrUpdateSalaryAsync(SalaryDetailsRequestDto request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                Console.WriteLine($"[DEBUG] Entering CreateOrUpdateSalaryAsync: EmployeeId={request.EmployeeId}, Month={request.Month}, Year={request.Year}, CompanyId={companyId}");

                // Fetch employee
                var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId);
                if (employee == null)
                {
                    Console.WriteLine($"[DEBUG] Employee not found: Id={request.EmployeeId}");
                    throw new Exception($"Employee with ID {request.EmployeeId} not found.");
                }

                // Use OrgId if available, otherwise fallback to CompanyId
                int orgId = employee.CompanyId;
                Console.WriteLine($"[DEBUG] Employee found: {employee.FullName}, OrgId={orgId}, CompanyId={companyId}");

                // Fetch enabled components
                var configs = await _configRepo.GetComponentConfigsByOrgAsync(orgId);

                // Fallback to company if no org configs
                if (!configs.Any())
                {
                    Console.WriteLine($"[DEBUG] No component configs found for OrgId={orgId}, trying CompanyId={companyId}");
                    configs = await _configRepo.GetComponentConfigsByCompanyAsync(companyId);
                }

                Console.WriteLine("[DEBUG] Raw component configs from DB:");
                foreach (var c in configs)
                    Console.WriteLine($"  ComponentName={c.ComponentName}, IsEnabled={c.IsEnabled}");

                var enabledComponents = configs
                    .Where(c => c.IsEnabled)
                    .Select(c =>
                    {
                        var mapped = ComponentNameMapper.MapToProperty(c.ComponentName);
                        Console.WriteLine($"[DEBUG] Mapping DB component '{c.ComponentName}' -> '{mapped}'");
                        return mapped;
                    })
                    .Where(mapped => !string.IsNullOrEmpty(mapped))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                Console.WriteLine("[DEBUG] Final enabled components set:");
                if (!enabledComponents.Any())
                    Console.WriteLine("  No components enabled for this OrgId/CompanyId!");
                else
                    foreach (var e in enabledComponents) Console.WriteLine($"  {e}");

                // Map request to entity using enabled components
                var entity = MapToEntityWithFiltering(request, enabledComponents, companyId);

                // Determine ignored components
                var allComponents = typeof(SalaryDetailsRequestDto).GetProperties()
                    .Where(p => p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?))
                    .Select(p => p.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var ignoredComponents = allComponents
                    .Except(enabledComponents, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                Console.WriteLine("[DEBUG] Ignored components:");
                if (!ignoredComponents.Any())
                    Console.WriteLine("  None");
                else
                    foreach (var ic in ignoredComponents) Console.WriteLine($"  {ic}");

                var savedEntity = await _salaryRepository.InsertOrUpdateSalaryAsync(entity);
                Console.WriteLine($"[DEBUG] Salary saved: SalaryId={savedEntity.SalaryId}, NetSalary={savedEntity.NetSalary}");

                return MapToResponseDto(savedEntity, ignoredComponents);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateOrUpdateSalaryAsync] ERROR: {ex.Message}");
                throw new Exception("Error while saving salary details.", ex);
            }
        }
        public async Task<byte[]> ExportSalaryAsync(int employeeId, int year, int month)
        {
            try
            {
                var salaries = await _salaryRepository.GetSalaryByEmployeeAsync(employeeId, year, month);
                return ExcelHelper.ExportToExcel(salaries.ToList(), "SalaryDetails");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error exporting salary for EmployeeId={employeeId}, Month={month}, Year={year}.", ex);
            }
        }
        public async Task<byte[]> ExportSalaryByEmployeeCodeAsync(string employeeCode, int year, int month)
        {
            int companyId = GetCurrentCompanyId();

            var employee = await _employeeRepository.GetByCodeAsync(employeeCode, companyId);
            if (employee == null)
                throw new Exception($"Employee with code '{employeeCode}' not found.");

            var salaries = await _salaryRepository.GetSalaryByEmployeeAsync(employee.Id, year, month);

            var exportList = salaries.Select(s => new SalaryExcelDto
            {
                EmployeeCode = employee.EmployeeCode,
                EmployeeName = employee.FullName, // ✅ Add Employee Name
                EmployeeCategory = s.EmployeeCategory,
                Month = s.Month,
                Year = s.Year,
                BasicSalary = s.BasicSalary,
                HRA = s.HRA,
                ConveyanceAllowance = s.ConveyanceAllowance,
                FixedAllowance = s.FixedAllowance,
                Bonus = s.Bonus,
                Arrears = s.Arrears,
                OvertimeHours = s.OvertimeHours,
                OvertimeRate = s.OvertimeRate,
                LeaveEncashment = s.LeaveEncashment,
                SpecialAllowance = s.SpecialAllowance,
                PFEmployee = s.PFEmployee,
                ESICEmployee = s.ESICEmployee,
                ProfessionalTax = s.ProfessionalTax,
                TDS = s.TDS,
                LoanRepayment = s.LoanRepayment,
                OtherDeductions = s.OtherDeductions,
                AbsentDays = s.AbsentDays,
                TotalWorkingDays = s.TotalWorkingDays,
                PaymentDate = DateTime.Now,
                GrossEarnings = s.GrossEarnings,
                TotalDeductions = s.TotalDeductions,
                NetSalary = s.NetSalary,
                CTC = s.CTC
                // Removed CreatedBy, Status, CreatedAt etc.
            }).ToList();

            return ExcelHelper.ExportToExcel(exportList, "SalaryDetails");
        }
        public async Task ImportSalaryAsync(Stream excelStream)
        {
            try
            {
                int compnayId = GetCurrentCompanyId();

                // Read Excel into DTO
                var salaryDtos = ExcelHelper.ImportFromExcel<SalaryExcelDto>(excelStream);

                foreach (var dto in salaryDtos)
                {
                    // 🔑 Find employee by code
                    var employee = await _employeeRepository.GetByCodeAsync(dto.EmployeeCode , compnayId);
                    if (employee == null)
                        throw new Exception($"Employee with code {dto.EmployeeCode} not found.");

                    // Map Excel DTO → Entity
                    var salaryEntity = new SalaryEntity
                    {
                        EmployeeId = employee.Id,  
                        EmployeeCategory = dto.EmployeeCategory,
                        Month = dto.Month,
                        Year = dto.Year,
                        BasicSalary = dto.BasicSalary,
                        HRA = dto.HRA,
                        ConveyanceAllowance = dto.ConveyanceAllowance,
                        FixedAllowance = dto.FixedAllowance,
                        Bonus = dto.Bonus,
                        Arrears = dto.Arrears,
                        OvertimeHours = dto.OvertimeHours,
                        OvertimeRate = dto.OvertimeRate,
                        LeaveEncashment = dto.LeaveEncashment,
                        SpecialAllowance = dto.SpecialAllowance,
                        PFEmployee = dto.PFEmployee,
                        ESICEmployee = dto.ESICEmployee,
                        ProfessionalTax = dto.ProfessionalTax,
                        TDS = dto.TDS,
                        LoanRepayment = dto.LoanRepayment,
                        OtherDeductions = dto.OtherDeductions,
                        AbsentDays = dto.AbsentDays,
                        TotalWorkingDays = dto.TotalWorkingDays,
                        PaymentDate = dto.PaymentDate,
                        CompanyId = compnayId,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = GetCurrentUserId(),
                        UpdatedBy = GetCurrentUserId(),
                        UpdatedAt = DateTime.UtcNow
                    };

                    // Insert/Update salary
                    await _salaryRepository.InsertOrUpdateSalaryAsync(salaryEntity);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error importing salary from Excel.", ex);
            }
        }
        public async Task BulkInsertOrUpdateSalariesByCodeAsync(IEnumerable<SalaryEntity> salaries)
        {
            if (salaries == null || !salaries.Any())
                throw new ArgumentException("No salaries provided for bulk insert/update.");

            int companyId = GetCurrentCompanyId();

            // Assign CompanyId to each salary
            foreach (var salary in salaries)
            {
                salary.CompanyId = companyId;
            }

            await _salaryRepository.BulkInsertOrUpdateSalariesByCodeAsync(salaries);
        }
        public async Task<SalaryDetailsResponseDto> GetSalaryByIdAsync(int salaryId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var entity = await _salaryRepository.GetSalaryByIdAsync(salaryId, companyId);
                return MapToResponseDto(entity);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salary by ID={salaryId}.", ex);
            }
        }

        public async Task<IEnumerable<MonthYearDto>> GetSalaryPeriodsAsync(int employeeId)
        {
            try
            {
                var raw = await _salaryRepository.GetSalaryPeriodsByEmployeeAsync(employeeId);
                return raw.Select(r => new MonthYearDto { Month = r.Month, Year = r.Year });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salary periods for EmployeeId={employeeId}.", ex);
            }
        }
        public async Task<IEnumerable<SalaryDetailsResponseDto>> GetSalaryByEmployeeAsync(int employeeId, int year, int month)
        {
            try
            {
                var list = await _salaryRepository.GetSalaryByEmployeeAsync(employeeId, year, month);
                return list.Select(e => MapToResponseDto(e));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salary data for EmployeeId={employeeId}, Month={month}, Year={year}.", ex);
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
        private SalaryEntity MapToEntityWithFiltering(SalaryDetailsRequestDto dto, HashSet<string> enabled, int companyId)
        {
            int userId = GetCurrentUserId();

            bool IsEnabled(string propName) => enabled.Contains(propName);

            // --- Earnings ---
            var basicSalary = IsEnabled(nameof(dto.BasicSalary)) ? dto.BasicSalary : 0m;
            var hra = IsEnabled(nameof(dto.HRA)) ? dto.HRA : 0m;
            var conveyance = IsEnabled(nameof(dto.ConveyanceAllowance)) ? dto.ConveyanceAllowance : 0m;
            var fixedAllowance = IsEnabled(nameof(dto.FixedAllowance)) ? dto.FixedAllowance : 0m;
            var bonus = IsEnabled(nameof(dto.Bonus)) ? dto.Bonus : 0m;
            var arrears = IsEnabled(nameof(dto.Arrears)) ? dto.Arrears : 0m;
            var overtimeHours = IsEnabled(nameof(dto.OvertimeHours)) ? dto.OvertimeHours : 0m;
            var overtimeRate = IsEnabled(nameof(dto.OvertimeRate)) ? dto.OvertimeRate : 0m;
            var leaveEncashment = IsEnabled(nameof(dto.LeaveEncashment)) ? dto.LeaveEncashment : 0m;
            var specialAllowance = IsEnabled(nameof(dto.SpecialAllowance)) ? dto.SpecialAllowance : 0m;

            // --- Deductions ---
            var pf = dto.PFEmployee; // always included
            var esic = IsEnabled(nameof(dto.ESICEmployee)) ? dto.ESICEmployee : 0m;
            var profTax = IsEnabled(nameof(dto.ProfessionalTax)) ? dto.ProfessionalTax : 0m;
            var tds = IsEnabled(nameof(dto.TDS)) ? dto.TDS : 0m;
            var loanRepayment = IsEnabled(nameof(dto.LoanRepayment)) ? dto.LoanRepayment : 0m;
            var otherDeductions = IsEnabled(nameof(dto.OtherDeductions)) ? dto.OtherDeductions : 0m;

            var overtimeAmount = overtimeHours * overtimeRate;
            var grossEarnings = basicSalary + hra + conveyance + fixedAllowance + bonus + arrears +
                                overtimeAmount + leaveEncashment + specialAllowance;
            var totalDeductions = pf + esic + profTax + tds + loanRepayment + otherDeductions;
            var netSalary = grossEarnings - totalDeductions;

            return new SalaryEntity
            {
                EmployeeId = dto.EmployeeId,
                Month = dto.Month,
                Year = dto.Year,
                EmployeeCategory = dto.EmployeeCategory,
                CompanyId = companyId,

                BasicSalary = basicSalary,
                HRA = hra,
                ConveyanceAllowance = conveyance,
                FixedAllowance = fixedAllowance,
                Bonus = bonus,
                Arrears = arrears,
                OvertimeHours = overtimeHours,
                OvertimeRate = overtimeRate,
                OvertimeAmount = overtimeAmount,
                LeaveEncashment = leaveEncashment,
                SpecialAllowance = specialAllowance,

                PFEmployee = pf,
                ESICEmployee = esic,
                ProfessionalTax = profTax,
                TDS = tds,
                LoanRepayment = loanRepayment,
                OtherDeductions = otherDeductions,

                AbsentDays = dto.AbsentDays,
                TotalWorkingDays = dto.TotalWorkingDays,
                Status = dto.Status,
                PaymentDate = dto.PaymentDate,

                GrossEarnings = grossEarnings,
                TotalDeductions = totalDeductions,
                NetSalary = netSalary,
                CTC = grossEarnings,
                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };
        }

     
        private SalaryDetailsResponseDto MapToResponseDto(SalaryEntity entity, List<string>? ignoredComponents = null)
        {
            return new SalaryDetailsResponseDto
            {
                SalaryId = entity.SalaryId,
                EmployeeId = entity.EmployeeId,
                Month = entity.Month,
                Year = entity.Year,
                EmployeeCategory = entity.EmployeeCategory,
                BasicSalary = entity.BasicSalary,
                HRA = entity.HRA,
                ConveyanceAllowance = entity.ConveyanceAllowance,
                FixedAllowance = entity.FixedAllowance,
                Bonus = entity.Bonus,
                Arrears = entity.Arrears,
                OvertimeHours = entity.OvertimeHours,
                OvertimeRate = entity.OvertimeRate,
                OvertimeAmount = entity.OvertimeAmount,
                LeaveEncashment = entity.LeaveEncashment,
                SpecialAllowance = entity.SpecialAllowance,
                PFEmployee = entity.PFEmployee,
                ESICEmployee = entity.ESICEmployee,
                ProfessionalTax = entity.ProfessionalTax,
                TDS = entity.TDS,
                LoanRepayment = entity.LoanRepayment,
                OtherDeductions = entity.OtherDeductions,
                AbsentDays = entity.AbsentDays,
                TotalWorkingDays = entity.TotalWorkingDays,
                Status = entity.Status,
                PaymentDate = entity.PaymentDate,
                GrossEarnings = entity.GrossEarnings,
                TotalDeductions = entity.TotalDeductions,
                NetSalary = entity.NetSalary,
                CTC = entity.CTC,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt ?? DateTime.MinValue,
                IgnoredComponents = ignoredComponents,
                CreatedBy= entity.CreatedBy,
              
            };
        }
        public async Task<byte[]> ExportAllSalariesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Fetch all salaries for this company
                var salaries = await _salaryRepository.GetAllSalariesByCompanyAsync(companyId);

                // Map to DTO so Excel has EmployeeCode + Name instead of Ids
                var exportList = salaries.Select(s => new SalaryExcelDto
                {
                    EmployeeCode = s.EmployeeCode,
                    EmployeeName = s.EmployeeName,   // ✅ Assuming your query includes this
                    EmployeeCategory = s.EmployeeCategory,
                    Month = s.Month,
                    Year = s.Year,
                    BasicSalary = s.BasicSalary,
                    HRA = s.HRA,
                    ConveyanceAllowance = s.ConveyanceAllowance,
                    FixedAllowance = s.FixedAllowance,
                    Bonus = s.Bonus,
                    Arrears = s.Arrears,
                    OvertimeHours = s.OvertimeHours,
                    OvertimeRate = s.OvertimeRate,
                    LeaveEncashment = s.LeaveEncashment,
                    SpecialAllowance = s.SpecialAllowance,
                    PFEmployee = s.PFEmployee,
                    ESICEmployee = s.ESICEmployee,
                    ProfessionalTax = s.ProfessionalTax,
                    TDS = s.TDS,
                    LoanRepayment = s.LoanRepayment,
                    OtherDeductions = s.OtherDeductions,
                    AbsentDays = s.AbsentDays,
                    TotalWorkingDays = s.TotalWorkingDays,
                    PaymentDate = DateTime.Now,
                    GrossEarnings = s.GrossEarnings,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    CTC = s.CTC
                }).ToList();

                return ExcelHelper.ExportToExcel(exportList, "AllSalaries");
            }
            catch (Exception ex)
            {
                throw new Exception("Error exporting all salaries.", ex);
            }
        }
        public async Task<decimal> GetBasicSalaryForEmployeeAsync(int employeeId, int year, int month)
        {
            var salary = await _salaryRepository.GetSalaryEmployeeIdAsync(employeeId, year, month);
            if (salary == null)
                throw new Exception($"Salary not found for EmployeeId={employeeId}, {month}/{year}");

            return salary.BasicSalary;
        }


        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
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
        public async Task<IEnumerable<SalaryListResponseDto>> GetAllSalariesByMonthAsync(int month)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var list = await _salaryRepository.GetAllSalaryByMonthAsync(companyId, month);
                var employeeIds = list.Select(x => x.EmployeeId).Distinct().ToList();
                var employees = await _employeeRepository.GetEmployeesByIdsAsync(employeeIds, companyId);
                var employeeDict = employees.ToDictionary(e => e.Id, e => e.FullName);

                return list.Select(s => new SalaryListResponseDto
                {
                    SalaryId = s.SalaryId,
                    EmployeeId = s.EmployeeId,
                    EmployeeName = employeeDict.ContainsKey(s.EmployeeId) ? employeeDict[s.EmployeeId] : "",
                    Month = s.Month,
                    Year = s.Year,
                    EmployeeCategory = s.EmployeeCategory,
                    BasicSalary = s.BasicSalary,
                    HRA = s.HRA,
                    ConveyanceAllowance = s.ConveyanceAllowance,
                    FixedAllowance = s.FixedAllowance,
                    Bonus = s.Bonus,
                    Arrears = s.Arrears,
                    OvertimeHours = s.OvertimeHours,
                    OvertimeRate = s.OvertimeRate,
                    OvertimeAmount = s.OvertimeAmount,
                    LeaveEncashment = s.LeaveEncashment,
                    SpecialAllowance = s.SpecialAllowance,
                    PFEmployee = s.PFEmployee,
                    ESICEmployee = s.ESICEmployee,
                    ProfessionalTax = s.ProfessionalTax,
                    TDS = s.TDS,
                    LoanRepayment = s.LoanRepayment,
                    OtherDeductions = s.OtherDeductions,
                    GrossEarnings = s.GrossEarnings,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    CTC = s.CTC,
                    AbsentDays = s.AbsentDays,
                    TotalWorkingDays = s.TotalWorkingDays,
                    Status = s.Status,
                    PaymentDate = s.PaymentDate,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salaries for month={month}.", ex);
            }
        }
        public async Task<IEnumerable<SalaryListResponseDto>> GetAllSalariesByYearAsync(int year)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var list = await _salaryRepository.GetAllSalaryByYearAsync(companyId, year);
                var employeeIds = list.Select(x => x.EmployeeId).Distinct().ToList();
                var employees = await _employeeRepository.GetEmployeesByIdsAsync(employeeIds, companyId);
                var employeeDict = employees.ToDictionary(e => e.Id, e => e.FullName);

                return list.Select(s => new SalaryListResponseDto
                {
                    SalaryId = s.SalaryId,
                    EmployeeId = s.EmployeeId,
                    EmployeeName = employeeDict.ContainsKey(s.EmployeeId) ? employeeDict[s.EmployeeId] : "",
                    Month = s.Month,
                    Year = s.Year,
                    EmployeeCategory = s.EmployeeCategory,
                    BasicSalary = s.BasicSalary,
                    HRA = s.HRA,
                    ConveyanceAllowance = s.ConveyanceAllowance,
                    FixedAllowance = s.FixedAllowance,
                    Bonus = s.Bonus,
                    Arrears = s.Arrears,
                    OvertimeHours = s.OvertimeHours,
                    OvertimeRate = s.OvertimeRate,
                    OvertimeAmount = s.OvertimeAmount,
                    LeaveEncashment = s.LeaveEncashment,
                    SpecialAllowance = s.SpecialAllowance,
                    PFEmployee = s.PFEmployee,
                    ESICEmployee = s.ESICEmployee,
                    ProfessionalTax = s.ProfessionalTax,
                    TDS = s.TDS,
                    LoanRepayment = s.LoanRepayment,
                    OtherDeductions = s.OtherDeductions,
                    GrossEarnings = s.GrossEarnings,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    CTC = s.CTC,
                    AbsentDays = s.AbsentDays,
                    TotalWorkingDays = s.TotalWorkingDays,
                    Status = s.Status,
                    PaymentDate = s.PaymentDate,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salaries for year={year}.", ex);
            }
        }
        public async Task<IEnumerable<SalaryListResponseDto>> GetSalariesByEmployeeIdAsync(int employeeId, int month, int year)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var salaryList = await _salaryRepository.GetSalaryByEmployeeIdAsync(employeeId, year, month, companyId);
                var employeeIds = salaryList.Select(s => s.EmployeeId).Distinct().ToList();
                var employees = await _employeeRepository.GetEmployeesByIdsAsync(employeeIds, companyId);
                var employeeDict = employees.ToDictionary(e => e.Id, e => e.FullName);

                return salaryList.Select(s => new SalaryListResponseDto
                {
                    SalaryId = s.SalaryId,
                    EmployeeId = s.EmployeeId,
                    EmployeeName = employeeDict.ContainsKey(s.EmployeeId) ? employeeDict[s.EmployeeId] : "",
                    Month = s.Month,
                    Year = s.Year,
                    EmployeeCategory = s.EmployeeCategory,
                    BasicSalary = s.BasicSalary,
                    HRA = s.HRA,
                    ConveyanceAllowance = s.ConveyanceAllowance,
                    FixedAllowance = s.FixedAllowance,
                    Bonus = s.Bonus,
                    Arrears = s.Arrears,
                    OvertimeHours = s.OvertimeHours,
                    OvertimeRate = s.OvertimeRate,
                    OvertimeAmount = s.OvertimeAmount,
                    LeaveEncashment = s.LeaveEncashment,
                    SpecialAllowance = s.SpecialAllowance,
                    PFEmployee = s.PFEmployee,
                    ESICEmployee = s.ESICEmployee,
                    ProfessionalTax = s.ProfessionalTax,
                    TDS = s.TDS,
                    LoanRepayment = s.LoanRepayment,
                    OtherDeductions = s.OtherDeductions,
                    GrossEarnings = s.GrossEarnings,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    CTC = s.CTC,
                    AbsentDays = s.AbsentDays,
                    TotalWorkingDays = s.TotalWorkingDays,
                    Status = s.Status,
                    PaymentDate = s.PaymentDate,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salaries for EmployeeId={employeeId}, Month={month}, Year={year}.", ex);
            }
        }
    }
}
