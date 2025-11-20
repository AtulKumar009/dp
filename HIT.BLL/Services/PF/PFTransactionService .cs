using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.PF;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.Salary;
using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.BLL.Services.SalaryCalculation;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.DTOs.ApprovalMaster;
using HIT.Common.DTOs.PF;
using HIT.Common.DTOs.Salary;
using HIT.Common.DTOs.StatusMaster;
using HIT.Common.Interfaces;
using HIT.Common.Validators;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.PF;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Interfaces.StatusMaster;
using HIT.DAL.Models.PF;
using HIT.DAL.Models.SalaryCalculation;
using HIT.DAL.Models.Status;
using HIT.DAL.Repositories.PF;
using HIT.DAL.Repositories.StatusMaster;
using Microsoft.AspNetCore.Http;
using Stripe.V2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.PF
{
    public class PFTransactionService : IPFTransactionService
    {
        private readonly IPFTransactionRepository _transactionRepo;
        private readonly IPFSettingsRepository _settingsRepo;
        private readonly IPFEmployeeMappingRepository _mappingRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IStatusMasterRespository _statusMasterRespository;
        private readonly ISalaryRepository _salaryRepo;
        private readonly ISalaryService _salaryService;
        private readonly IEmployeeRepository _employeeRepository;

        // Approval / GenericRequest services
        private readonly IGenericRequestService _genericRequestService;
        private readonly IApprovalMasterService _approvalMasterService;
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly IApprovalRuleService _approvalRuleService;
        private readonly IApprovalRuleRoleService _approvalRuleRoleService;
        private readonly IRequestTypeMasterService _requestTypeMasterService;
        private readonly IContributionRuleService _contributionRuleService;
        private readonly IEmployeeSalaryService _employeeSalaryService;
        private readonly ICalculatedSalaryService _calculatedSalaryService;


        private StatusMasterResponse approvedStatus;

        public PFTransactionService(
            IPFTransactionRepository transactionRepo,
            IPFSettingsRepository settingsRepo,
            IPFEmployeeMappingRepository mappingRepo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IStatusMasterRespository statusMasterRespository,
            ISalaryRepository salaryRepository,
            ISalaryService salaryService,
            IGenericRequestService genericRequestService,
            IApprovalMasterService approvalMasterService,
            IEmployeeRoleMappingService employeeRoleMappingService,
            IApprovalRuleService approvalRuleService,
            IApprovalRuleRoleService approvalRuleRoleService,
            IRequestTypeMasterService requestTypeMasterService,
            IContributionRuleService contributionRuleService,
            IEmployeeRepository employeeRepository,
            IEmployeeSalaryService employeeSalaryService,
            ICalculatedSalaryService calculatedSalaryService
        )
        {
            _transactionRepo = transactionRepo;
            _settingsRepo = settingsRepo;
            _mappingRepo = mappingRepo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _statusMasterRespository = statusMasterRespository;
            _salaryRepo = salaryRepository;
            _salaryService = salaryService;
            _contributionRuleService = contributionRuleService;
            _genericRequestService = genericRequestService;
            _approvalMasterService = approvalMasterService;
            _employeeRoleMappingService = employeeRoleMappingService;
            _approvalRuleService = approvalRuleService;
            _approvalRuleRoleService = approvalRuleRoleService;
            _requestTypeMasterService = requestTypeMasterService;
            _employeeRepository = employeeRepository;
            _employeeSalaryService= employeeSalaryService;
            _calculatedSalaryService= calculatedSalaryService;
        }
        private async Task<int> ResolveRequestTypeIdAsync(int companyId, string typeName, string typeCodeFallback = null)
        {
            var types = await _requestTypeMasterService.GetAllRequestTypesAsync();

            var byName = types.FirstOrDefault(t =>
                t.CompanyId == companyId &&
                t.RequestTypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase));

            if (byName != null) return byName.RequestTypeId;

            if (!string.IsNullOrWhiteSpace(typeCodeFallback))
            {
                var byCode = types.FirstOrDefault(t =>
                    t.CompanyId == companyId &&
                    string.Equals(t.RequestTypeCode, typeCodeFallback, StringComparison.OrdinalIgnoreCase));
                if (byCode != null) return byCode.RequestTypeId;
            }

            // Still missing → create automatically

            var newType = await _requestTypeMasterService.CreateRequestTypeAsync(new RequestTypeMasterRequest
            {

                RequestTypeName = typeName,
                RequestTypeCode = typeCodeFallback ?? typeName.ToUpper(),

            });

            return newType.RequestTypeId;
        }
        public async Task<PFTransactionResponse> CreatePfTransactionAsync(PFTransactionRequest request)
        {
            try
            {
                if (request == null)
                    throw new ArgumentNullException(nameof(request), "Invalid Request");

                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                var userName = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name ||
                        c.Type == "name" ||
                        c.Type.EndsWith("/name"))?.Value;

                if (string.IsNullOrWhiteSpace(userName))
                    throw new ArgumentException("CreatedBy is required.");

                // 1️⃣ Load statuses
                var pendingStatus = await GetOrCreateStatusAsync("PENDING", "Pending");
                approvedStatus ??= await GetOrCreateStatusAsync("APPROVED", "Approved");

                // 2️⃣ Normalize payroll month
                var payrollMonth = new DateTime(request.PayrollMonth.Year, request.PayrollMonth.Month, 1);

                // 3️⃣ PF settings
                var settings = await _settingsRepo.GetActiveSettingsAsync(companyId, payrollMonth);
                if (settings == null || !settings.IsPfEnabled)
                    throw new InvalidOperationException("PF is not enabled for this company.");

                // 4️⃣ Employee mapping
                var mapping = await _mappingRepo.GetPFEmployeeMappingByEmployeeIdAsync(request.EmployeeId, companyId, payrollMonth);
                if (mapping == null || mapping.IsOptedOut)
                    throw new InvalidOperationException("Employee not mapped to PF.");

                // 5️⃣ Salary fetch (master salary - robust)
                var salaryData = await _employeeSalaryService.GetSalaryByEmployeeId(request.EmployeeId);
                if (salaryData == null)
                    throw new InvalidOperationException("Salary details not found for employee.");

                // 6️⃣ Calculate wageConsidered & applied components
                decimal wageConsidered = 0;
                List<string> componentsToUse = new List<string>();

                if (!string.IsNullOrEmpty(mapping.OverrideCalculationType) && mapping.AppliesOnComponents != null && mapping.AppliesOnComponents.Any())
                {
                    componentsToUse = mapping.AppliesOnComponents;
                    foreach (var field in componentsToUse)
                    {
                        switch (field.ToLower())
                        {
                            case "basic": wageConsidered += salaryData.BasicSalary; break;
                            case "hra": wageConsidered += salaryData.HRA; break;
                            case "bonus": wageConsidered += salaryData.Bonus; break;
                            case "specialallowance": wageConsidered += salaryData.SpecialAllowance; break;
                        }
                    }
                }
                else if (settings.AppliesOnComponents != null && settings.AppliesOnComponents.Any())
                {
                    componentsToUse = settings.AppliesOnComponents;
                    foreach (var field in componentsToUse)
                    {
                        switch (field.ToLower())
                        {
                            case "basic": wageConsidered += salaryData.BasicSalary; break;
                            case "hra": wageConsidered += salaryData.HRA; break;
                            case "bonus": wageConsidered += salaryData.Bonus; break;
                            case "specialallowance": wageConsidered += salaryData.SpecialAllowance; break;
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(settings.CustomFormula))
                {
                    componentsToUse.AddRange(new[] { "Basic", "HRA", "Bonus", "SpecialAllowance" });

                    string formula = settings.CustomFormula
                        .Replace("Basic", salaryData.BasicSalary.ToString())
                        .Replace("HRA", salaryData.HRA.ToString())
                        .Replace("Bonus", salaryData.Bonus.ToString())
                        .Replace("SpecialAllowance", salaryData.SpecialAllowance.ToString());

                    wageConsidered = Convert.ToDecimal(new System.Data.DataTable().Compute(formula, ""));
                }
                else
                {
                    wageConsidered = salaryData.BasicSalary;
                    componentsToUse.Add("Basic");
                }

                // 7️⃣ PF wage limit (after calculation)
                if (settings.IsRestrictedToWageLimit && wageConsidered > settings.WageLimit)
                    wageConsidered = (decimal)settings.WageLimit;

                // 8️⃣ Contribution calculation
                decimal employeeContribution = 0;
                decimal employerContribution = 0;
                string formulaUsed;

                if (!string.IsNullOrEmpty(mapping.OverrideCalculationType) && mapping.OverridePercentage > 0)
                {
                    employeeContribution = (decimal)((wageConsidered * mapping.OverridePercentage) / 100);
                    employerContribution = (decimal)((wageConsidered * mapping.OverridePercentage) / 100);
                    formulaUsed = $"Override {mapping.OverrideCalculationType} {mapping.OverridePercentage}%";
                }
                else if (!string.IsNullOrEmpty(settings.CustomFormula))
                {
                    employeeContribution = (wageConsidered * settings.EmployeeShare) / 100;
                    employerContribution = (wageConsidered * settings.EmployerShare) / 100;
                    formulaUsed = settings.CustomFormula;
                }
                else
                {
                    employeeContribution = (wageConsidered * settings.EmployeeShare) / 100;
                    employerContribution = (wageConsidered * settings.EmployerShare) / 100;
                    formulaUsed = $"{settings.CalculationType} {settings.EmployeeShare}/{settings.EmployerShare}";
                }

                var rules = await _contributionRuleService.GetAllContributionRulesAsync();
                var contributionsByAccount = new List<ContributionByAccountDto>();

                foreach (var rule in rules.Where(r => r.IsActive))
                {
                    decimal empShare = 0, empErShare = 0;
                    decimal baseWage = wageConsidered;

                    if (rule.HasCeiling && rule.CeilingAmount.HasValue)
                        baseWage = Math.Min(wageConsidered, rule.CeilingAmount.Value);

                    if (!rule.IsEmployerShare)
                        empShare = (baseWage * rule.Percentage) / 100;

                    if (rule.IsEmployerShare)
                    {
                        empErShare = (baseWage * rule.Percentage) / 100;
                        if (rule.MaxContribution.HasValue)
                            empErShare = Math.Min(empErShare, rule.MaxContribution.Value);
                    }

                    contributionsByAccount.Add(new ContributionByAccountDto
                    {
                        AccountCode = rule.Code,
                        EmployeeShare = empShare,
                        EmployerShare = empErShare
                    });
                }

                // 9️⃣ Create PF transaction
                var transaction = new PFTransaction
                {
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    PFSettingsId = settings.PFSettingsId,
                    PFEmployeeMappingId = mapping.PFEmployeeMappingId,
                    PayrollMonth = payrollMonth,
                    WageConsidered = wageConsidered,
                    EmployeeContribution = employeeContribution,
                    EmployerContribution = employerContribution,
                    TotalContribution = employeeContribution + employerContribution,
                    FormulaUsed = formulaUsed,
                    TransactionStatusId = pendingStatus.StatusId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                var newTransactionId = await _transactionRepo.CreatePfTransactionAsync(transaction);

                // 🔟 Insert contributions by account
                var contributions = contributionsByAccount.Select(c => new PFTransactionContribution
                {
                    PFTransactionId = newTransactionId,
                    AccountCode = c.AccountCode,
                    EmployeeShare = c.EmployeeShare,
                    EmployerShare = c.EmployerShare,
                    CreatedBy = userName
                }).ToList();

                await AddContributionsAsync(newTransactionId, contributionsByAccount);

                // 1️⃣1️⃣ Update main Salary table (always)
                await _salaryRepo.UpdatePFAsync(request.EmployeeId, payrollMonth.Year, payrollMonth.Month, employeeContribution);

                // 1️⃣2️⃣ Update CalculatedSalary table (if record exists)
                // First get CalculatedSalaryId for this employee/month
                var calculatedSalaryRecord = await _calculatedSalaryService.GetCalculatedSalaryByEmployeeIdAsync(request.EmployeeId);
                var calcForMonth = calculatedSalaryRecord
                    ?.FirstOrDefault(x => x.Year == payrollMonth.Year && x.Month == payrollMonth.Month);

                if (calcForMonth != null)
                {
                    bool pfUpdated = await _calculatedSalaryService.UpdateEmployeePF(calcForMonth.CalculatedSalaryId, employeeContribution);

                    if (!pfUpdated)
                        Console.WriteLine($"[WARN] CalculatedSalary PF update failed for CalculatedSalaryId={calcForMonth.CalculatedSalaryId}");
                }
                else
                {
                    Console.WriteLine($"[WARN] No CalculatedSalary found for EmployeeId={request.EmployeeId}, Year={payrollMonth.Year}, Month={payrollMonth.Month}");
                }

                // ✅ Return response
                return new PFTransactionResponse
                {
                    PFTransactionId = newTransactionId,
                    EmployeeId = transaction.EmployeeId,
                    CompanyId = transaction.CompanyId,
                    PFSettingsId = transaction.PFSettingsId,
                    PFEmployeeMappingId = transaction.PFEmployeeMappingId,
                    PayrollMonth = transaction.PayrollMonth,
                    WageConsidered = transaction.WageConsidered,
                    EmployeeContribution = transaction.EmployeeContribution,
                    EmployerContribution = transaction.EmployerContribution,
                    TotalContribution = transaction.TotalContribution,
                    FormulaUsed = transaction.FormulaUsed,
                    TransactionStatusId = transaction.TransactionStatusId,
                    CreatedAt = transaction.CreatedAt,
                    CreatedBy = transaction.CreatedBy,
                    AppliesOnComponents = componentsToUse ?? new List<string>(),
                    ContributionsByAccount = contributionsByAccount
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] PFTransactionService.CreatePfTransactionAsync failed: " + ex.Message);
                throw;
            }
        }


        private async Task<StatusMasterResponse> GetOrCreateStatusAsync(string statusCode, string statusName)
        {
            int companyId = GetCurrentCompanyId();
            var statuses = await _statusMasterRespository.GetAllStatusesAsync(companyId);

            var existing = statuses?.FirstOrDefault(s =>
                string.Equals(s.StatusCode, statusCode, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(s.StatusName, statusName, StringComparison.OrdinalIgnoreCase));

            if (existing != null) return MapToResponse(existing);

            var userName = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Name ||
                    c.Type == "name" || c.Type.EndsWith("/name"))?.Value;

            var model = new StatusMasterModel
            {
                StatusCode = statusCode,
                StatusName = statusName,
                CompanyId = companyId,
                CreatedBy = userName,
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            };

            var newId = await _statusMasterRespository.CreateStatusAsync(model);

            return new StatusMasterResponse
            {
                StatusId = newId,
                StatusCode = statusCode,
                StatusName = statusName,
                CompanyId = companyId,
                CreatedBy = userName,
                IsActive = true,
                CreatedOn = model.CreatedOn
            };
        }

        private StatusMasterResponse MapToResponse(StatusMasterModel model) => new()
        {
            StatusId = model.StatusId,
            StatusCode = model.StatusCode,
            StatusName = model.StatusName,
            CompanyId = model.CompanyId,
            CreatedBy = model.CreatedBy,
            IsActive = model.IsActive,
            CreatedOn = model.CreatedOn
        };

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

        private async Task<int> EnsurePFTransactionRequestTypeAsync(int companyId)
        {
            // 1️⃣ Get all request types
            var types = await _requestTypeMasterService.GetAllRequestTypesAsync();

            // 2️⃣ Check if PFTransaction already exists
            var existing = types.FirstOrDefault(t =>
                t.CompanyId == companyId &&
                t.RequestTypeName.Equals("PFTransaction", StringComparison.OrdinalIgnoreCase));

            if (existing != null)
                return existing.RequestTypeId;

            // 3️⃣ Otherwise create it
            var created = await _requestTypeMasterService.CreateRequestTypeAsync(new RequestTypeMasterRequest
            {
                RequestTypeName = "PFTransaction",
                RequestTypeCode = "PFTRAN"
            });

            return created.RequestTypeId;
        }

     
        // Safe wrapper to get employee-role mappings; adapt to your service method name
        private async Task<IEnumerable<dynamic>> _employee_role_mapping_safe_get_all_async()
        {
            // The AdvancePaymentService used: _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeAsync()
            // If your service returns a concrete DTO, replace dynamic with that type and call the real method.
            var mappings = await _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeAsync();
            return mappings;
        }


        public async Task<updatePFTransactionResponse> UpdatePFTransactionAsync(UpdatePFTransactionRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.PFTransactionId <= 0)
                throw new ArgumentException("Invalid PFTransactionId.");

            int companyId = GetCurrentCompanyId();
            var transaction = await _transactionRepo.GetPFTransactionByIdAsync(request.PFTransactionId, companyId);
            if (transaction == null)
                throw new KeyNotFoundException($"PFTransaction with ID {request.PFTransactionId} not found.");

            // Only update fields if provided
            if (request.WageConsidered.HasValue)
                transaction.WageConsidered = request.WageConsidered.Value;

            if (request.EmployeeContribution.HasValue)
                transaction.EmployeeContribution = request.EmployeeContribution.Value;

            if (request.EmployerContribution.HasValue)
                transaction.EmployerContribution = request.EmployerContribution.Value;

            if (!string.IsNullOrWhiteSpace(request.FormulaUsed))
                transaction.FormulaUsed = request.FormulaUsed;

            // Recalculate total if contributions changed
            if (request.EmployeeContribution.HasValue || request.EmployerContribution.HasValue)
                transaction.TotalContribution = transaction.EmployeeContribution + transaction.EmployerContribution;

            if (request.TransactionStatusId.HasValue)
                transaction.TransactionStatusId = request.TransactionStatusId.Value;

            if (request.ProcessedAt.HasValue)
                transaction.ProcessedAt = request.ProcessedAt.Value;
            else if (request.TransactionStatusId.HasValue && request.TransactionStatusId.Value == 2)
                transaction.ProcessedAt = DateTime.UtcNow;

            // Audit
            transaction.UpdatedAt = DateTime.UtcNow;
            transaction.UpdatedBy = GetCurrentUserId();

            // Call DAL
            await _transactionRepo.UpdatePFTransactionAsync1(transaction, new List<string>
    {
        request.WageConsidered.HasValue ? "WageConsidered" : null,
        request.EmployeeContribution.HasValue ? "EmployeeContribution" : null,
        request.EmployerContribution.HasValue ? "EmployerContribution" : null,
        (request.EmployeeContribution.HasValue || request.EmployerContribution.HasValue) ? "TotalContribution" : null,
        !string.IsNullOrWhiteSpace(request.FormulaUsed) ? "FormulaUsed" : null,
        request.TransactionStatusId.HasValue ? "TransactionStatusId" : null,
        request.ProcessedAt.HasValue || (request.TransactionStatusId.HasValue && request.TransactionStatusId.Value == 2) ? "ProcessedAt" : null,
        "UpdatedAt",
        "UpdatedBy"
    }.Where(f => f != null).ToList());

            return new updatePFTransactionResponse
            {
                PFTransactionId = transaction.PFTransactionId,
                WageConsidered = transaction.WageConsidered,
                EmployeeContribution = transaction.EmployeeContribution,
                EmployerContribution = transaction.EmployerContribution,
                TotalContribution = transaction.TotalContribution,
                FormulaUsed = transaction.FormulaUsed,
                TransactionStatusId = transaction.TransactionStatusId,
                ProcessedAt = transaction.ProcessedAt,
                UpdatedAt = transaction.UpdatedAt,
                UpdatedBy = transaction.UpdatedBy
            };
        }
        public async Task<GetPFTransactionResponse?> GetPfTransactionByIdAsync(int PFTransactionId)
        {
            int companyId = GetCurrentCompanyId();
            var transaction = await _transactionRepo.GetPFTransactionByIdAsync(PFTransactionId, companyId);
            if (transaction == null)
                return null;

            // 🔹 Load contributions
            var contributions = await _transactionRepo.GetContributionsByTransactionIdAsync(transaction.PFTransactionId);

            return new GetPFTransactionResponse
            {
                PFTransactionId = transaction.PFTransactionId,
                EmployeeId = transaction.EmployeeId,
                CompanyId = transaction.CompanyId,
                PFSettingsId = transaction.PFSettingsId,
                PFEmployeeMappingId = transaction.PFEmployeeMappingId,
                PayrollMonth = transaction.PayrollMonth,
                WageConsidered = transaction.WageConsidered,
                ProcessedAt=   transaction.ProcessedAt,
                EmployeeContribution = transaction.EmployeeContribution,
                EmployerContribution = transaction.EmployerContribution,
                TotalContribution = transaction.TotalContribution,
                FormulaUsed = transaction.FormulaUsed,
                TransactionStatusId = transaction.TransactionStatusId,
                CreatedAt = transaction.CreatedAt,
                
                CreatedBy = transaction.CreatedBy,
                UpdatedAt = transaction.UpdatedAt,
                UpdatedBy = transaction.UpdatedBy,

                // 🔹 Map contributions into DTO
                ContributionsByAccount = contributions.Select(c => new ContributionByAccountDto
                {
                    AccountCode = c.AccountCode,
                    EmployeeShare = c.EmployeeShare,
                    EmployerShare = c.EmployerShare
                }).ToList()
            };
        }


        public async Task<List<GetPFTransactionResponse>> GetAllPFTransactionsAsync()
        {
            int companyId = GetCurrentCompanyId();
            var transactions = await _transactionRepo.GetAllPFTransactionsAsync(companyId);
            if (transactions == null || !transactions.Any())
                return new List<GetPFTransactionResponse>();

            var responses = new List<GetPFTransactionResponse>();

            foreach (var t in transactions)
            {
                var contributions = await _transactionRepo.GetContributionsByTransactionIdAsync(t.PFTransactionId);

                responses.Add(new GetPFTransactionResponse
                {
                    PFTransactionId = t.PFTransactionId,
                    EmployeeId = t.EmployeeId,
                    CompanyId = t.CompanyId,
                    PFSettingsId = t.PFSettingsId,
                    PFEmployeeMappingId = t.PFEmployeeMappingId,
                    PayrollMonth = t.PayrollMonth,
                    WageConsidered = t.WageConsidered,
                    EmployeeContribution = t.EmployeeContribution,
                    EmployerContribution = t.EmployerContribution,
                    TotalContribution = t.TotalContribution,
                    FormulaUsed = t.FormulaUsed,
                    ProcessedAt=t.ProcessedAt,
                    TransactionStatusId = t.TransactionStatusId,
                    CreatedAt = t.CreatedAt,
                    CreatedBy = t.CreatedBy,
                    UpdatedAt = t.UpdatedAt,
                    UpdatedBy = t.UpdatedBy,
                    ContributionsByAccount = contributions.Select(c => new ContributionByAccountDto
                    {
                        AccountCode = c.AccountCode,
                        EmployeeShare = c.EmployeeShare,
                        EmployerShare = c.EmployerShare
                    }).ToList()
                });
            }

            return responses;
        }

        public async Task<updatePFTransactionResponse> ChangeTransactionStatusAsync(int pfTransactionId, string newStatusCode)
        {
            if (string.IsNullOrWhiteSpace(newStatusCode))
                throw new ArgumentNullException(nameof(newStatusCode), "Status code is required.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();
          

            // 1️⃣ Fetch transaction
            var transaction = await _transactionRepo.GetPFTransactionByIdAsync(pfTransactionId, companyId);
            if (transaction == null)
                throw new KeyNotFoundException("PFTransaction not found.");

            // 2️⃣ Fetch or create new status
            var newStatus = await GetOrCreateStatusAsync(newStatusCode, newStatusCode);
            transaction.TransactionStatusId = newStatus.StatusId;
            transaction.UpdatedAt = DateTime.UtcNow;
            transaction.UpdatedBy = userId;

            // 3️⃣ Save changes
            await _transactionRepo.UpdatePFTransactionAsync(transaction);

            // 4️⃣ Return response (lightweight version)
            return new updatePFTransactionResponse
            {
                PFTransactionId = transaction.PFTransactionId,
                EmployeeId = transaction.EmployeeId,
                
                PayrollMonth = transaction.PayrollMonth,
                WageConsidered = transaction.WageConsidered,
                EmployeeContribution = transaction.EmployeeContribution,
                EmployerContribution = transaction.EmployerContribution,
                TotalContribution = transaction.TotalContribution,
                FormulaUsed = transaction.FormulaUsed,
                TransactionStatusId = transaction.TransactionStatusId,
                UpdatedAt = transaction.UpdatedAt,
                UpdatedBy = transaction.UpdatedBy,
                ContributionsByAccount = new List<ContributionByAccountDto>()
            };
        }


        public async Task AddContributionsAsync(int transactionId, List<ContributionByAccountDto> contributions)
        {
            if (contributions == null || !contributions.Any())
                throw new ArgumentException("Contributions list cannot be null or empty.", nameof(contributions));

            var entities = contributions.Select(c => new HIT.DAL.Models.PF.PFTransactionContribution
            {
                PFTransactionId = transactionId,
                AccountCode = c.AccountCode,
                EmployeeShare = c.EmployeeShare,
                EmployerShare = c.EmployerShare,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _httpContextAccessor.HttpContext?.User?.Identity?.Name
            }).ToList();

            await _transactionRepo.AddContributionsAsync(transactionId, entities);
        }
      
        public async Task<byte[]> GeneratePFSubmissionFileAsync(DateTime payrollMonth)
        {
            int compnayId = GetCurrentCompanyId();
            var transactions = await GetAllPFTransactionsAsync();
            var filteredTransactions = transactions
                .Where(t => t.PayrollMonth.Year == payrollMonth.Year &&
                            t.PayrollMonth.Month == payrollMonth.Month)
                .ToList();

            if (!filteredTransactions.Any())
                throw new InvalidOperationException("No PF transactions found for the selected month.");

            var pfFileGen = new PFFileGenerator(_employeeRepository);
            var pfRecords = await pfFileGen.MapTransactionsToPFRecordsAsync(filteredTransactions , compnayId);

            return await pfFileGen.GeneratePFFileBytesAsync(pfRecords); // just bytes
        }
    }
}
