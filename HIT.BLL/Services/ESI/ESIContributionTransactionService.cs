using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.ESI;
using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.BLL.Services.SalaryCalculation;
using HIT.Common.DTOs.ESI;
using HIT.Common.Enums.ESI;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.ESI;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models.ESI;
using HIT.DAL.Repositories.ESI;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyModel;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ESI
{
    public class ESIContributionTransactionService :IESIContributionTransactionService
    {
        private readonly IESIContributionTransactionRepository _ESIContributionTransactionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmployeeSalaryService _employeeSalaryService;
        private readonly ITokenHelper _tokenHelper;
        private readonly IESIRuleService _ruleService;
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeESIDetailsService _employeeESIDetailsService;
        private readonly ISalaryRepository _salaryRepository;
        private readonly IEmployeeESIDetailsRepository _employeeESIDetailsRepository;
        private readonly ICalculatedSalaryService _calculatedSalaryService;
        private readonly ILogger<ESIContributionTransactionService> _logger;
        private readonly IDepartmentService _departmentService;



        public ESIContributionTransactionService(
            IESIContributionTransactionRepository eSIContributionTransactionRepository,
             ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor,
            IEmployeeESIDetailsService employeeESIDetailsService,
            IEmployeeSalaryService employeeSalaryService,
            IESIRuleService ruleService,
              ISalaryRepository salaryRepository,
              IEmployeeESIDetailsRepository employeeESIDetailsRepository,
              ICalculatedSalaryService calculatedSalaryService,
                  ILogger<ESIContributionTransactionService> logger,
                  IEmployeeService employeeService,
                  IDepartmentService departmentService

       )
        {
            _ESIContributionTransactionRepository = eSIContributionTransactionRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _ruleService = ruleService;
            _salaryRepository = salaryRepository;
            _employeeESIDetailsService = employeeESIDetailsService;
            _employeeESIDetailsRepository = employeeESIDetailsRepository;
            _employeeSalaryService = employeeSalaryService;
            _calculatedSalaryService = calculatedSalaryService;
            _logger = logger;
            _employeeService= employeeService;
            _departmentService= departmentService;
        }

        public async Task<List<GetESIContributionTransactionResponse>> GetAllESIContributionTransactionsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Fetch all transactions (with EmployeeName and ESINumber already joined)
                var transactions = await _ESIContributionTransactionRepository.GetAllESIContributionTransactionsAsync(companyId);

                if (!transactions.Any())
                    return new List<GetESIContributionTransactionResponse>();

                // Map repository model to DTO
                var response = transactions.Select(tx => new GetESIContributionTransactionResponse
                {
                    ContributionId = tx.ContributionId,
                    CompanyId = tx.CompanyId,
                    EmployeeId = tx.EmployeeId,
                    RuleId = tx.RuleId,
                    EmployeeName = tx.EmployeeName ?? "N/A",
                    ESINumber = tx.ESINumber ?? "N/A",
                    Month = tx.Month,
                    Year = tx.Year,
                    PayDays = tx.PayDays,
                    ESIWages = tx.ESIWages,
                    EmployeeContribution = tx.EmployeeContribution,
                    EmployerContribution = tx.EmployerContribution,
                    TotalContribution = tx.TotalContribution,
                    CreatedBy = tx.CreatedBy,
                    CreatedAt = tx.CreatedAt,
                    UpdatedBy = tx.UpdatedBy,
                    UpdatedAt = tx.UpdatedAt
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to fetch ESI Contribution Transactions: {ex.Message}");
                throw;
            }
        }





        public async Task<ESIContributionTransactionResponse?> GetESIContributionTransactionsByIDAsync(int contributionId)
        {
            int companyId = GetCurrentCompanyId();

            try
            {
                var transaction = await _ESIContributionTransactionRepository
                    .GetESIContributionTransactionByIdAsync(contributionId, companyId);
                var employee = await _employeeService.GetByIdAsync(transaction.EmployeeId);
                string employeeCode = employee?.EmployeeCode;
                string employeeName = employee?.FullName;

                if (transaction == null)
                    return null; 

                var response = new ESIContributionTransactionResponse
                {
                    ContributionId = transaction.ContributionId,
                    CompanyId = transaction.CompanyId,
                    EmployeeId = transaction.EmployeeId,
                    EmployeeName= employeeName,
                    PayCode= employeeCode,
                    RuleId = transaction.RuleId,
                    Month = transaction.Month,
                    Year = transaction.Year,
                    PayDays = transaction.PayDays,
                    ESIWages = transaction.ESIWages,
                    EmployeeContribution = transaction.EmployeeContribution,
                    EmployerContribution = transaction.EmployerContribution,
                    TotalContribution = transaction.TotalContribution,
                    CreatedBy = transaction.CreatedBy,
                    CreatedAt = transaction.CreatedAt
                };

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetESIContributionTransactionAsync failed: {ex.Message}");
                throw;
            }
        }




        public async Task<ESIContributionTransactionResponse> CreateESIContributionTransactionsAsync(ESIContributionTransactionRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                _logger.LogInformation("Creating ESI Contribution transaction for EmployeeId={EmployeeId}, RuleId={RuleId}, Month={Month}, Year={Year}",
                    request.EmployeeId, request.RuleId, request.Month, request.Year);
                var employee = await _employeeService.GetByIdAsync(request.EmployeeId);
                
                string employeeCode = employee?.EmployeeCode;
                string employeeName = employee?.FullName;
                int deparment = (int)(employee?.DepartmentId);
                var department = await _departmentService.GetByIdAsync(deparment);

                // 1️⃣ Get Employee ESI details
                var employeeEsi = await _employeeESIDetailsRepository.GetEmployeeESIDetailsByEmployeeIdAsync(request.EmployeeId, companyId);
                if (employeeEsi == null || !employeeEsi.IsApplicable)
                {
                    _logger.LogWarning("Employee {EmployeeId} is NOT applicable for ESI.", request.EmployeeId);
                    throw new InvalidOperationException("Employee is not applicable for ESI.");
                }
                _logger.LogDebug("EmployeeESI: {@EmployeeEsi}", employeeEsi);

                // 2️⃣ Get ESI rule
                var esiRule = await _ruleService.GetESIRuleByIdAsync(request.RuleId);
                if (esiRule == null || !esiRule.IsActive)
                {
                    _logger.LogWarning("ESI Rule {RuleId} is INVALID or INACTIVE.", request.RuleId);
                    throw new InvalidOperationException("Invalid or inactive ESI rule.");
                }
                _logger.LogDebug("ESI Rule details: {@EsiRule}", esiRule);
                var ESINUMBER = await _employeeESIDetailsRepository.GetEmployeeESIDetailsByEmployeeIdAsync(userId , companyId);
                // 3️⃣ Get Employee Salary
                var salary = await _employeeSalaryService.GetSalaryByEmployeeId(request.EmployeeId);
                if (salary == null)
                {
                    _logger.LogWarning("Salary not found for EmployeeId={EmployeeId}, Month={Month}, Year={Year}",
                        request.EmployeeId, request.Month, request.Year);
                    throw new InvalidOperationException("Salary record not found for employee.");
                }
                _logger.LogDebug("Salary Object: {@Salary}", salary);

                // Quick summary log of salary
                _logger.LogInformation("Salary details: Basic={Basic} | HRA={HRA} | Conv={Conv} | Special={Special} | Bonus={Bonus} | Gross={Gross} | Deduction={Deduction} | Net={Net}",
                    salary.BasicSalary, salary.HRA, salary.ConveyanceAllowance, salary.SpecialAllowance, salary.Bonus, salary.GrossEarnings, salary.TotalDeductions, salary.NetSalary);

                // 4️⃣ Calculate ESI Wages
                decimal esiWages = 0;
                var componentsChecked = new List<string>();
                foreach (var component in esiRule.ESIApplicableComponents)
                {
                    switch (component)
                    {
                        case ESIComponent.Basic:
                            esiWages += salary.BasicSalary;
                            componentsChecked.Add($"Basic:{salary.BasicSalary}");
                            _logger.LogDebug("Added BasicSalary: {Value}, Running ESIWages={ESIWages}", salary.BasicSalary, esiWages);
                            break;
                        case ESIComponent.HRA:
                            esiWages += salary.HRA;
                            componentsChecked.Add($"HRA:{salary.HRA}");
                            _logger.LogDebug("Added HRA: {Value}, Running ESIWages={ESIWages}", salary.HRA, esiWages);
                            break;
                        case ESIComponent.Conveyance:
                            esiWages += salary.ConveyanceAllowance;
                            componentsChecked.Add($"Conveyance:{salary.ConveyanceAllowance}");
                            _logger.LogDebug("Added ConveyanceAllowance: {Value}, Running ESIWages={ESIWages}", salary.ConveyanceAllowance, esiWages);
                            break;
                        case ESIComponent.SpecialAllowance:
                            esiWages += salary.SpecialAllowance;
                            componentsChecked.Add($"SpecialAllowance:{salary.SpecialAllowance}");
                            _logger.LogDebug("Added SpecialAllowance: {Value}, Running ESIWages={ESIWages}", salary.SpecialAllowance, esiWages);
                            break;
                        case ESIComponent.Bonus:
                            esiWages += salary.Bonus;
                            componentsChecked.Add($"Bonus:{salary.Bonus}");
                            _logger.LogDebug("Added Bonus: {Value}, Running ESIWages={ESIWages}", salary.Bonus, esiWages);
                            break;
                        default:
                            _logger.LogWarning("Unknown ESIComponent: {Component}", component);
                            break;
                    }
                }
                _logger.LogInformation("ESI Calculation: Components Used=[{Components}] | ESIWagesBeforeCeiling={ESIWages}",
                    string.Join(", ", componentsChecked), esiWages);

                if (esiWages == 0)
                {
                    _logger.LogWarning("ESIWages calculated as ZERO. Check if salary fields or rule components are incorrect or zero-valued.");
                }

                // Apply wage ceiling
                var originalEsiWages = esiWages;
                esiWages = Math.Min(esiWages, esiRule.WageCeiling);
                _logger.LogInformation("ESIWages after WageCeiling({Ceiling}): {ESIWages}", esiRule.WageCeiling, esiWages);

                // 5️⃣ Calculate contributions
                decimal employeeContribution = Math.Round(esiWages * (esiRule.EmployeeContributionRate / 100), 2);
                decimal employerContribution = Math.Round(esiWages * (esiRule.EmployerContributionRate / 100), 2);
                decimal totalContribution = employeeContribution + employerContribution;

                _logger.LogInformation(
                    "Contributions: Employee={EmployeeContribution}, Employer={EmployerContribution}, Total={TotalContribution}",
                    employeeContribution, employerContribution, totalContribution);

                if (employeeContribution == 0 && employerContribution == 0)
                {
                    _logger.LogWarning("Both Employee and Employer ESI contributions are ZERO. Wage and/or rates might be zero!");
                }

                // 6️⃣ Create transaction object
                var transaction = new ESIContributionTransaction
                {
                    CompanyId = companyId,
                    EmployeeId = request.EmployeeId,
                    RuleId = request.RuleId,
                    Month = request.Month,
                    Year = request.Year,
                    PayDays = request.PayDays,
                    ESIWages = esiWages,
                    EmployeeContribution = employeeContribution,
                    EmployerContribution = employerContribution,
                    TotalContribution = totalContribution,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _logger.LogDebug("Prepared transaction: {@Transaction}", transaction);

                // 7️⃣ Save transaction
                int newId = await _ESIContributionTransactionRepository.CreateESIContributionTransactionAsync(transaction);
                _logger.LogInformation("Inserted transaction to DB: newId={NewId}", newId);

                // 8️⃣ Update employee salary in DB
                salary.ESICEmployee = employeeContribution;
                salary.TotalDeductions += employeeContribution;
                salary.NetSalary = salary.GrossEarnings - salary.TotalDeductions;
                await _salaryRepository.UpdateEmployeeESIAsync(request.EmployeeId, request.Year, request.Month, employeeContribution);
                _logger.LogInformation("Updated salary record for EmployeeId={EmployeeId}, New ESICEmployee={ESICEmployee}", request.EmployeeId, employeeContribution);
                var calculatedSalaries = await _calculatedSalaryService.GetCalculatedSalaryByEmployeeIdAsync(request.EmployeeId);

                // Suppose you want the salary for the current period (request.Month, request.Year)
                var salaryToUpdate = calculatedSalaries
                    .FirstOrDefault(s => s.Month == request.Month && s.Year == request.Year);

                if (salaryToUpdate != null)
                {
                    await _calculatedSalaryService.UpdateEmployeeESIC(salaryToUpdate.CalculatedSalaryId, employeeContribution);
                    _logger.LogInformation(
                        "Updated ESICEmployee in CalculatedSalary table for EmployeeId={EmployeeId}, SalaryId={CalculatedSalaryId}",
                        request.EmployeeId, salaryToUpdate.CalculatedSalaryId);
                }
                else
                {
                    _logger.LogWarning(
                        "No CalculatedSalary found for EmployeeId={EmployeeId}, Month={Month}, Year={Year}",
                        request.EmployeeId, request.Month, request.Year);
                }

                _logger.LogInformation(
                    "Triggered calculated salary regeneration for Month={Month}, Year={Year}",
                    request.Month, request.Year);
                // 10️⃣ Map to response
                return new ESIContributionTransactionResponse
                {
                    ContributionId = newId,
                    CompanyId = transaction.CompanyId,
                    EmployeeId = transaction.EmployeeId,
                    EmployeeName= employeeCode,
                    PayCode= employeeName,
                    Department = department?.Name,                 
                    ESINumber = ESINUMBER?.ESINumber,
                    RuleId = transaction.RuleId,
                    Month = transaction.Month,
                    Year = transaction.Year,
                    PayDays = transaction.PayDays,
                    ESIWages = transaction.ESIWages,
                    EmployeeContribution = transaction.EmployeeContribution,
                    EmployerContribution = transaction.EmployerContribution,
                    TotalContribution = transaction.TotalContribution,
                    CreatedBy = transaction.CreatedBy,
                    CreatedAt = transaction.CreatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in CreateESIContributionTransactionsAsync for EmployeeId={EmployeeId}, RuleId={RuleId}, Month={Month}, Year={Year}",
                    request.EmployeeId, request.RuleId, request.Month, request.Year);
                throw;
            }
        }


        public async Task<byte[]> ExportESIStatementExcelAsync(int month, int year)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("Exporting ESI Statement Excel for CompanyId: {CompanyId}, Month: {Month}, Year: {Year}", companyId, month, year);

                // 1️⃣ Fetch transactions with employee and department info
                var transactions = await _ESIContributionTransactionRepository.GetESIContributionReportAsync(companyId, month, year);

                if (transactions == null || !transactions.Any())
                {
                    _logger.LogWarning("No ESI transactions found for export for CompanyId: {CompanyId}, Month: {Month}, Year: {Year}", companyId, month, year);
                    return Array.Empty<byte>();
                }

                // 2️⃣ Map directly to DTO for Excel export
                var reportList = transactions.Select(t => new ESIContributionReportDTO
                {
                    ContributionId = t.ContributionId,
                    CompanyId = t.CompanyId,
                    EmployeeId = t.EmployeeId,
                    RuleId = t.RuleId,
                    Month = t.Month,
                    Year = t.Year,
                    PayDays = t.PayDays,
                    ESIWages = t.ESIWages,
                    EmployeeContribution = t.EmployeeContribution,
                    EmployerContribution = t.EmployerContribution,
                    TotalContribution = t.TotalContribution,
                    CreatedBy = t.CreatedBy,
                    CreatedAt = t.CreatedAt,
                    EmployeeName = t.EmployeeName,
                    Department = t.Department,
                    PayCode = t.PayCode,
                    ESINumber = t.ESINumber,
                }).ToList();

                // 3️⃣ Export to Excel
                var excelBytes = ESIExcelHelper.ExportESIStatementToExcel(reportList, month, year);
                _logger.LogInformation("Successfully exported ESI Statement Excel for {Count} transactions for CompanyId: {CompanyId}, Month: {Month}, Year: {Year}", reportList.Count, companyId, month, year);
                return excelBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while exporting ESI Statement Excel for Month: {Month}, Year: {Year}", month, year);
                throw;
            }
        }



        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

    }
}
