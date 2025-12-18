using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.Common.DTOs;
using HIT.Common.DTOs.SalaryCalculation;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Models.SalaryCalculation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.SalaryCalculation
{
    public class EmployeeSalaryService : IEmployeeSalaryService
    {
        private readonly IEmployeeSalaryRepository _employeeSalaryRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<EmployeeSalaryService> _logger;
        private readonly IEmployeeService _employeeService;

        public EmployeeSalaryService(
            IEmployeeSalaryRepository employeeSalaryRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<EmployeeSalaryService> logger,
            IEmployeeService employeeService)
        {
            _employeeSalaryRepository = employeeSalaryRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
            _employeeService = employeeService;
        }

        // ✅ CREATE
        public async Task<EmployeeSalaryResponse?> CreateEmployeeSalaryAsync(EmployeeSalaryRequest employeeSalary)
        {
            try
            {
                if (employeeSalary == null)
                    throw new ArgumentNullException(nameof(employeeSalary), "EmployeeSalaryRequest cannot be null");

                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var entity = MapToEntity(employeeSalary, companyId, userId);
                CalculateSalary(entity);
                var createdEntity = await _employeeSalaryRepository.CreateEmployeeSalaryAsync(entity);

                if (createdEntity == null)
                    throw new Exception("Failed to create employee salary record.");

                return MapToResponse(createdEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EmployeeSalaryService.CreateEmployeeSalaryAsync");
                throw;
            }
        }

        // ✅ UPDATE
        public async Task<bool> UpdateEmployeeSalaryAsync(EmployeeSalaryUpdateRequest updateRequest)
        {
            if (updateRequest == null)
                throw new ArgumentNullException(nameof(updateRequest));

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new EmployeeSalaryEntity
            {
                EmployeeSalaryEntityID = updateRequest.EmployeeSalaryEntityID,
                EmployeeId = updateRequest.EmployeeId,
                EmployeeCode = updateRequest.EmployeeCode,
                EmployeeName = updateRequest.EmployeeName,
                BasicSalary = updateRequest.BasicSalary,
                HRA = updateRequest.HRA,
                ConveyanceAllowance = updateRequest.ConveyanceAllowance,
                FixedAllowance = updateRequest.FixedAllowance,
                Bonus = updateRequest.Bonus,
                Arrears = updateRequest.Arrears,
                OvertimeRate = updateRequest.OvertimeRate,
                LeaveEncashment = updateRequest.LeaveEncashment,
                SpecialAllowance = updateRequest.SpecialAllowance,
                PFEmployee = updateRequest.PFEmployee,
                ESICEmployee = updateRequest.ESICEmployee,
                ProfessionalTax = updateRequest.ProfessionalTax,
                TDS = updateRequest.TDS,
                LoanRepayment = updateRequest.LoanRepayment,
                OtherDeductions = updateRequest.OtherDeductions,
                CompanyId = companyId,
                UpdatedBy = userId,
                UpdatedAt = DateTime.UtcNow
            };

            CalculateSalary(entity);

            var rows = await _employeeSalaryRepository.UpdateEmployeeSalaryAsync(entity);
            return rows > 0;
        }

        // ✅ GET BY ID
        public async Task<EmployeeSalaryResponse?> GetEmployeeSalaryByIdAsync(int salaryId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var entity = await _employeeSalaryRepository.GetEmployeeSalaryByIdAsync(salaryId, companyId);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EmployeeSalaryService.GetEmployeeSalaryByIdAsync");
                throw;
            }
        }
        public async Task<EmployeeSalaryResponse?> GetSalaryByEmployeeId(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var entity = await _employeeSalaryRepository.GetSalaryByEmployeeId(employeeId, companyId);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EmployeeSalaryService.GetEmployeeSalaryByIdAsync");
                throw;
            }
        }

        // ✅ GET ALL
        public async Task<List<EmployeeSalaryResponse>> GetAllEmployeeSalariesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var entities = await _employeeSalaryRepository.GetAllEmployeeSalariesAsync(companyId);
                return entities.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EmployeeSalaryService.GetAllEmployeeSalariesAsync");
                throw;
            }
        }

        // ✅ BULK INSERT OR UPDATE
        public async Task<int> BulkInsertOrUpdateAsync(IEnumerable<EmployeeSalaryRequest> salaries)
        {
            try
            {
                if (salaries == null || !salaries.Any())
                    throw new ArgumentException("Salary list cannot be empty.");

                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var entities = salaries.Select(s => MapToEntity(s, companyId, userId)).ToList();
                return await _employeeSalaryRepository.BulkInsertOrUpdateAsync(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EmployeeSalaryService.BulkInsertOrUpdateAsync");
                throw;
            }
        }

        // 🧩 MAPPERS
        private static EmployeeSalaryEntity MapToEntity(EmployeeSalaryRequest dto, int companyId, int userId)
        {
            return new EmployeeSalaryEntity
            {
                EmployeeId = dto.EmployeeId,
                EmployeeCode = dto.EmployeeCode,
                EmployeeName = dto.EmployeeName,
                BasicSalary = dto.BasicSalary,
                HRA = dto.HRA,
                ConveyanceAllowance = dto.ConveyanceAllowance,
                FixedAllowance = dto.FixedAllowance,
                Bonus = dto.Bonus,
                Arrears = dto.Arrears,
                OvertimeRate = dto.OvertimeRate,
                LeaveEncashment = dto.LeaveEncashment,
                SpecialAllowance = dto.SpecialAllowance,
                PFEmployee = dto.PFEmployee,
                ESICEmployee = dto.ESICEmployee,
                ProfessionalTax = dto.ProfessionalTax,
                TDS = dto.TDS,
                LoanRepayment = dto.LoanRepayment,
                OtherDeductions = dto.OtherDeductions,
                CompanyId = companyId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static EmployeeSalaryResponse MapToResponse(EmployeeSalaryEntity entity)
        {
            return new EmployeeSalaryResponse
            {
                EmployeeSalaryEntityID = entity.EmployeeSalaryEntityID,
                EmployeeId = entity.EmployeeId,
                EmployeeCode = entity.EmployeeCode,
                EmployeeName = entity.EmployeeName,
                BasicSalary = entity.BasicSalary,
                HRA = entity.HRA,
                ConveyanceAllowance = entity.ConveyanceAllowance,
                FixedAllowance = entity.FixedAllowance,
                Bonus = entity.Bonus,
                Arrears = entity.Arrears,
                OvertimeRate = entity.OvertimeRate,
                LeaveEncashment = entity.LeaveEncashment,
                SpecialAllowance = entity.SpecialAllowance,
                PFEmployee = entity.PFEmployee,
                ESICEmployee = entity.ESICEmployee,
                ProfessionalTax = entity.ProfessionalTax,
                TDS = entity.TDS,
                LoanRepayment = entity.LoanRepayment,
                OtherDeductions = entity.OtherDeductions,
                GrossEarnings = entity.GrossEarnings,
                TotalDeductions = entity.TotalDeductions,
                NetSalary = entity.NetSalary,
                CTC = entity.CTC,
                CompanyId = entity.CompanyId,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedBy = entity.UpdatedBy
            };
        }

        // 🧾 AUTH HELPERS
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
        public async Task<byte[]> ExportEmployeeSalariesToExcelAsync()
        {
            try
            {
                var salaries = await GetAllEmployeeSalariesAsync();

                var exportData = salaries.Select(s => new EmployeeSalaryExportDto
                {
                    EmployeeCode = s.EmployeeCode,
                    EmployeeName = s.EmployeeName,

                    BasicSalary = s.BasicSalary,
                    HRA = s.HRA,
                    ConveyanceAllowance = s.ConveyanceAllowance,
                    FixedAllowance = s.FixedAllowance,
                    Bonus = s.Bonus,
                    Arrears = s.Arrears,
                    SpecialAllowance = s.SpecialAllowance,

                    OvertimeRate = s.OvertimeRate,
                    LeaveEncashment = s.LeaveEncashment,

                    PFEmployee = s.PFEmployee,
                    ESICEmployee = s.ESICEmployee,
                    ProfessionalTax = s.ProfessionalTax,
                    TDS = s.TDS,
                    LoanRepayment = s.LoanRepayment,
                    OtherDeductions = s.OtherDeductions,

                    GrossEarnings = s.GrossEarnings,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    CTC = s.CTC
                }).ToList();

                return ExcelHelper.ExportToExcel(exportData, "Payroll_Report");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting payroll report.");
                throw;
            }
        }
        public async Task<SalaryImportResult> ImportEmployeeSalariesFromExcelAsync(IFormFile file)
        {
            var result = new SalaryImportResult();

            try
            {
                if (file == null || file.Length == 0)
                    throw new Exception("Please upload a valid Excel file.");

                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                using var stream = file.OpenReadStream();

                var importedData =
                    ExcelHelper.ImportFromExcel<EmployeeSalaryImportDto>(stream);

                result.TotalRows = importedData.Count;

                var allEmployees = await _employeeService.GetAllAsync();
                var employeeMap = allEmployees.ToDictionary(
                    e => e.EmployeeCode,
                    StringComparer.OrdinalIgnoreCase
                );

                var salaryRequests = new List<EmployeeSalarySystemRequest>();

                foreach (var row in importedData)
                {
                    try
                    {
                        // -----------------------------
                        // Basic validation
                        // -----------------------------
                        if (string.IsNullOrWhiteSpace(row.EmployeeCode))
                            throw new Exception("EmployeeCode is missing.");

                        if (!employeeMap.TryGetValue(row.EmployeeCode, out var employee))
                            throw new Exception($"Employee not found.");

                        if (row.BasicSalary < 0)
                            throw new Exception("Basic Salary cannot be negative.");

                        // -----------------------------
                        // Map input → system entity
                        // -----------------------------
                        var systemEntity = MapToEntity(
                            new EmployeeSalarySystemRequest
                            {
                                EmployeeId = employee.Id,
                                EmployeeCode = row.EmployeeCode,
                                EmployeeName = row.EmployeeName,

                                BasicSalary = row.BasicSalary,
                                HRA = row.HRA,
                                ConveyanceAllowance = row.ConveyanceAllowance,
                                FixedAllowance = row.FixedAllowance,
                                Bonus = row.Bonus,
                                Arrears = row.Arrears,
                                OvertimeRate = row.OvertimeRate,
                                LeaveEncashment = row.LeaveEncashment,
                                SpecialAllowance = row.SpecialAllowance,

                                PFEmployee = row.PFEmployee,
                                ESICEmployee = row.ESICEmployee,
                                ProfessionalTax = row.ProfessionalTax,
                                TDS = row.TDS,
                                LoanRepayment = row.LoanRepayment,
                                OtherDeductions = row.OtherDeductions
                            },
                            companyId,
                            userId
                        );

                        // -----------------------------
                        // System calculation (ONLY HERE)
                        // -----------------------------
                        CalculateSalary(systemEntity);

                        salaryRequests.Add(
                            MapEntityToSystemRequest(systemEntity)
                        );

                        result.SuccessCount++;
                    }
                    catch (Exception rowEx)
                    {
                        result.FailedCount++;

                        var userMessage =
                            $"Employee {row.EmployeeCode}: {rowEx.Message}";

                        result.Errors.Add(userMessage);

                        // Full technical log (for you)
                        _logger.LogError(rowEx,
                            "Salary import failed for EmployeeCode={Code}",
                            row.EmployeeCode);
                    }
                }

                // -----------------------------
                // Bulk DB operation (only valid rows)
                // -----------------------------
                if (salaryRequests.Any())
                    await BulkInsertOrUpdateSystemAsync(salaryRequests);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Salary import failed.");

                // User-safe top-level error
                result.Errors.Add(
                    "Salary import failed due to an unexpected error. Please contact support."
                );

                return result;
            }
        }

        public class SalaryImportResult
        {
            public int TotalRows { get; set; }
            public int SuccessCount { get; set; }
            public int FailedCount { get; set; }
            public List<string> Errors { get; set; } = new();
        }
        private void ValidateImportRow(EmployeeSalaryImportDto s)
        {
            if (string.IsNullOrWhiteSpace(s.EmployeeCode))
                throw new Exception("EmployeeCode is required.");

            if (s.BasicSalary < 0)
                throw new Exception($"Invalid BasicSalary for {s.EmployeeCode}");

            if (s.HRA < 0 || s.FixedAllowance < 0 || s.Bonus < 0)
                throw new Exception($"Negative earning values for {s.EmployeeCode}");

            if (s.PFEmployee < 0 || s.TDS < 0)
                throw new Exception($"Negative deductions for {s.EmployeeCode}");
        }
        public async Task<int> BulkInsertOrUpdateSystemAsync(IEnumerable<EmployeeSalarySystemRequest> salaries)
        {
            if (salaries == null || !salaries.Any())
                throw new ArgumentException("Salary list cannot be empty.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entities = salaries.Select(s => MapToEntity(s, companyId, userId)).ToList();
            return await _employeeSalaryRepository.BulkInsertOrUpdateAsync(entities);
        }

        private static void CalculateSalary(EmployeeSalaryEntity entity)
        {
            // 1️⃣ Calculate Gross Earnings
            entity.GrossEarnings = entity.BasicSalary
                + entity.HRA
                + entity.ConveyanceAllowance
                + entity.FixedAllowance
                + entity.Bonus
                + entity.Arrears
                + entity.LeaveEncashment
                + entity.SpecialAllowance
                + (entity.OvertimeRate); // if overtime is in amount, otherwise multiply by hours

            // 2️⃣ Calculate Total Deductions
            entity.TotalDeductions = entity.PFEmployee
                + entity.ESICEmployee
                + entity.ProfessionalTax
                + entity.TDS
                + entity.LoanRepayment
                + entity.OtherDeductions;

            // 3️⃣ Calculate Net Salary
            entity.NetSalary = entity.GrossEarnings - entity.TotalDeductions;

            // 4️⃣ Calculate CTC (if your CTC includes employer contributions, adjust accordingly)
            entity.CTC = entity.NetSalary + entity.PFEmployee + entity.ESICEmployee;
        }
        private static EmployeeSalaryEntity MapToEntity(EmployeeSalarySystemRequest dto, int companyId, int userId)
        {
            return new EmployeeSalaryEntity
            {
                EmployeeId = dto.EmployeeId,
                EmployeeCode = dto.EmployeeCode,
                EmployeeName = dto.EmployeeName,
                BasicSalary = dto.BasicSalary,
                HRA = dto.HRA,
                ConveyanceAllowance = dto.ConveyanceAllowance,
                FixedAllowance = dto.FixedAllowance,
                Bonus = dto.Bonus,
                Arrears = dto.Arrears,
                OvertimeRate = dto.OvertimeRate,
                LeaveEncashment = dto.LeaveEncashment,
                SpecialAllowance = dto.SpecialAllowance,
                PFEmployee = dto.PFEmployee,
                ESICEmployee = dto.ESICEmployee,
                ProfessionalTax = dto.ProfessionalTax,
                TDS = dto.TDS,
                LoanRepayment = dto.LoanRepayment,
                OtherDeductions = dto.OtherDeductions,
                GrossEarnings = dto.GrossEarnings,
                TotalDeductions = dto.TotalDeductions,
                NetSalary = dto.NetSalary,
                CTC = dto.CTC,
                CompanyId = companyId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };
        }
        public async Task<bool> UpdateSalaryByEmployeeIdAsync(EmployeeSalaryPartialUpdateRequest updateRequest)
        {
            try
            {
                if (updateRequest == null)
                    throw new ArgumentNullException(nameof(updateRequest));

                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var existingEntity = await _employeeSalaryRepository.GetSalaryByEmployeeId(updateRequest.EmployeeId, companyId);
                if (existingEntity == null)
                {
                    _logger.LogWarning("No EmployeeSalary found for EmployeeId {EmployeeId} in CompanyId {CompanyId}", updateRequest.EmployeeId, companyId);
                    return false;
                }

                // ✅ Update only provided fields
                existingEntity.EmployeeCode = updateRequest.EmployeeCode ?? existingEntity.EmployeeCode;
                existingEntity.EmployeeName = updateRequest.EmployeeName ?? existingEntity.EmployeeName;
                existingEntity.BasicSalary = updateRequest.BasicSalary ?? existingEntity.BasicSalary;
                existingEntity.HRA = updateRequest.HRA ?? existingEntity.HRA;
                existingEntity.ConveyanceAllowance = updateRequest.ConveyanceAllowance ?? existingEntity.ConveyanceAllowance;
                existingEntity.FixedAllowance = updateRequest.FixedAllowance ?? existingEntity.FixedAllowance;
                existingEntity.Bonus = updateRequest.Bonus ?? existingEntity.Bonus;
                existingEntity.Arrears = updateRequest.Arrears ?? existingEntity.Arrears;
                existingEntity.OvertimeRate = updateRequest.OvertimeRate ?? existingEntity.OvertimeRate;
                existingEntity.LeaveEncashment = updateRequest.LeaveEncashment ?? existingEntity.LeaveEncashment;
                existingEntity.SpecialAllowance = updateRequest.SpecialAllowance ?? existingEntity.SpecialAllowance;
                existingEntity.PFEmployee = updateRequest.PFEmployee ?? existingEntity.PFEmployee;
                existingEntity.ESICEmployee = updateRequest.ESICEmployee ?? existingEntity.ESICEmployee;
                existingEntity.ProfessionalTax = updateRequest.ProfessionalTax ?? existingEntity.ProfessionalTax;
                existingEntity.TDS = updateRequest.TDS ?? existingEntity.TDS;
                existingEntity.LoanRepayment = updateRequest.LoanRepayment ?? existingEntity.LoanRepayment;
                existingEntity.OtherDeductions = updateRequest.OtherDeductions ?? existingEntity.OtherDeductions;

                existingEntity.UpdatedAt = DateTime.UtcNow;
                existingEntity.UpdatedBy = userId;

                CalculateSalary(existingEntity);

                int rowsAffected = await _employeeSalaryRepository.UpdateSalaryByEmployeeIdAsync(existingEntity);

                if (rowsAffected > 0)
                {
                    _logger.LogInformation("✅ Updated EmployeeSalary successfully for EmployeeId {EmployeeId} by UserId {UserId}", updateRequest.EmployeeId, userId);
                    return true;
                }
                else
                {
                    _logger.LogWarning("⚠️ Failed to update EmployeeSalary for EmployeeId {EmployeeId} — no rows affected", updateRequest.EmployeeId);
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "❌ UpdateSalaryByEmployeeIdAsync failed — request object was null");
                throw; // rethrow to let higher layers handle bad requests
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Unexpected error occurred while updating salary for EmployeeId {EmployeeId}", updateRequest?.EmployeeId);
                return false; // swallow generic exception to prevent crash
            }
        }


        // Helper to map entity back to SystemRequest to avoid duplicate code
        private static EmployeeSalarySystemRequest MapEntityToSystemRequest(EmployeeSalaryEntity entity)
        {
            return new EmployeeSalarySystemRequest
            {
                EmployeeId = entity.EmployeeId,
                EmployeeCode = entity.EmployeeCode,
                EmployeeName = entity.EmployeeName,
                BasicSalary = entity.BasicSalary,
                HRA = entity.HRA,
                ConveyanceAllowance = entity.ConveyanceAllowance,
                FixedAllowance = entity.FixedAllowance,
                Bonus = entity.Bonus,
                Arrears = entity.Arrears,
                OvertimeRate = entity.OvertimeRate,
                LeaveEncashment = entity.LeaveEncashment,
                SpecialAllowance = entity.SpecialAllowance,
                PFEmployee = entity.PFEmployee,
                ESICEmployee = entity.ESICEmployee,
                ProfessionalTax = entity.ProfessionalTax,
                TDS = entity.TDS,
                LoanRepayment = entity.LoanRepayment,
                OtherDeductions = entity.OtherDeductions,
                GrossEarnings = entity.GrossEarnings,
                TotalDeductions = entity.TotalDeductions,
                NetSalary = entity.NetSalary,
                CTC = entity.CTC
            };
        }
    }
}
