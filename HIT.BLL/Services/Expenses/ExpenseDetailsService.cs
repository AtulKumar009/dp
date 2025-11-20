using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.Expenses;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.StatusMaster;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.DTOs.ApprovalMaster;
using HIT.Common.DTOs.Expenses;
using HIT.Common.DTOs.StatusMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Expenses;
using HIT.DAL.Models.Expenses;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Expenses
{
    public class ExpenseDetailsService : IExpenseDetailsService
    {
        private readonly IExpenseDetailsRepository _expenseDetailsRepository;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IApprovalMasterService _approvalMasterService;
        private readonly IStatusMasterService _statusMasterService;
        private readonly IRequestTypeMasterService _requestTypeMasterService;
        private readonly IGenericRequestService _genericRequestService;
        private readonly IApprovalRuleService _approvalRuleService;
        private readonly IApprovalRuleRoleService _approvalRuleRoleService;
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly IRoleService _roleService;
        private readonly IHeaderService _headerService;

        public ExpenseDetailsService(
            IExpenseDetailsRepository expenseDetailsRepository,
            ICloudinaryService cloudinaryService,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IApprovalMasterService approvalMasterService,
            IStatusMasterService statusMasterService,
            IRequestTypeMasterService requestTypeMasterService,
            IGenericRequestService genericRequestService,
            IApprovalRuleService approvalRuleService,
            IApprovalRuleRoleService approvalRuleRoleService,
            IEmployeeRoleMappingService employeeRoleMappingService,
            IHeaderService headerService,
            IRoleService roleService
            )
        {
            _expenseDetailsRepository = expenseDetailsRepository;
            _cloudinaryService = cloudinaryService;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _approvalMasterService = approvalMasterService;
            _statusMasterService = statusMasterService;
            _requestTypeMasterService = requestTypeMasterService;
            _genericRequestService = genericRequestService;
            _approvalRuleService = approvalRuleService;
            _approvalRuleRoleService = approvalRuleRoleService;
            _employeeRoleMappingService = employeeRoleMappingService;
            _roleService = roleService;
            _headerService = headerService;
        }

        public async Task<ExpenseDetailsResponse?> GetExpenseDetailsByIdAsync(int expenseDetailsId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var entity = await _expenseDetailsRepository.GetExpenseDetailsByIdAsync(expenseDetailsId, companyId);
                if (entity == null) return null;

                return new ExpenseDetailsResponse
                {
                    ExpenseDetailsId = entity.ExpenseDetailsId,
                    HeaderId = entity.HeaderId,
                    ExpenseDetailsName = entity.ExpenseDetailsName,
                    ExpenseDate = entity.ExpenseDate,
                    StatusId = entity.StatusId,
                    
                    ExpenseLastDate = entity.ExpenseLastDate,
                    Amount = entity.Amount,
                    Description = entity.Description,
                    FileName = entity.FileName,
                    FilePath = entity.FilePath,
                    FileType = entity.FileType,
                    CompanyId = entity.CompanyId,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = entity.CreatedOn,
                    CustomApproverIds = entity.CustomApproverIds  // <--- ADD THIS LINE
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting ExpenseDetailsId {expenseDetailsId}: {ex.Message}", ex);
            }
        }
        public async Task<List<ExpenseDetailsResponse>> GetExpenseDetailsByEmployeeIdAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var entities = await _expenseDetailsRepository.GetExpenseDetailsByEmployeeIdAsync(employeeId, companyId);

                if (entities == null)
                    return new List<ExpenseDetailsResponse>();

                return entities.Select(entity => new ExpenseDetailsResponse
                {
                    ExpenseDetailsId = entity.ExpenseDetailsId,
                    HeaderId = entity.HeaderId,
                    ExpenseDetailsName = entity.ExpenseDetailsName,
                    ExpenseDate = entity.ExpenseDate,
                    ExpenseLastDate = entity.ExpenseLastDate,
                    StatusId = entity.StatusId,
                    Amount = entity.Amount,
                    Description = entity.Description,
                    FileName = entity.FileName,
                    FilePath = entity.FilePath,
                    FileType = entity.FileType,
                    CompanyId = entity.CompanyId,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = entity.CreatedOn,
                    CustomApproverIds = entity.CustomApproverIds,
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting ExpenseDetails by EmployeeId {employeeId}: {ex.Message}", ex);
            }
        }

        public async Task<List<ExpenseDetailsResponse>> GetAllExpenseDetailsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var entities = await _expenseDetailsRepository.GetAllExpenseDetailsAsync(companyId);
                if (entities == null || !entities.Any()) return new List<ExpenseDetailsResponse>();

                // Map each entity → DTO
                return entities.Select(entity => new ExpenseDetailsResponse
                {
                    ExpenseDetailsId = entity.ExpenseDetailsId,
                    HeaderId = entity.HeaderId,
                    ExpenseDetailsName = entity.ExpenseDetailsName,
                    ExpenseDate = entity.ExpenseDate,
                    ExpenseLastDate = entity.ExpenseLastDate,
                    Amount = entity.Amount,
                    StatusId = entity.StatusId,
                    Description = entity.Description,
                    FileName = entity.FileName,
                    FilePath = entity.FilePath,
                    FileType = entity.FileType,
                    CompanyId = entity.CompanyId,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = entity.CreatedOn,
                    CustomApproverIds = entity.CustomApproverIds,
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all ExpenseDetails: {ex.Message}", ex);
            }
        }
        public async Task<ExpenseDetailsResponse> CreateExpenseDetailsAsync(ExpenseDetailsRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                if (string.IsNullOrWhiteSpace(request.ExpenseDetailsName))
                    throw new ArgumentException("Expense name cannot be empty.");

                if (request.Amount <= 0)
                    throw new ArgumentException("Amount must be greater than zero.");

                // 1️⃣ Upload file if provided
                string filePath = string.Empty;
                if (request.File != null)
                {
                    using var stream = request.File.OpenReadStream();
                    filePath = await _cloudinaryService.UploadImageAsync(stream, request.File.FileName);
                }

                // 2️⃣ Fetch or Create Pending Status
                var statuses = await _statusMasterService.GetAllStatusByAsync();
                var pendingStatus = statuses.FirstOrDefault(s => s.StatusName.Equals("Pending", StringComparison.OrdinalIgnoreCase));

                if (pendingStatus == null)
                {
                    var pendingStatusRequest = new StatusMasterRequest
                    {
                        StatusName = "Pending",
                        StatusCode = "Auto-created status for new expense submissions",
                    };
                    var newStatus = await _statusMasterService.CreateStatusAsync(pendingStatusRequest);

                    pendingStatus = new StatusMasterResponse
                    {
                        StatusId = newStatus.StatusId,
                        StatusName = "Pending"
                    };
                }

                int statusPendingId = pendingStatus.StatusId;

                // 3️⃣ Fetch Header Details
                var header = await _headerService.GetHeaderByIdAsync(request.HeaderId);
                var allowedToUserIds = header.AllowedToUserIds ?? new List<int>();

                if (allowedToUserIds.Any() && !allowedToUserIds.Contains(userId))
                {
                    throw new UnauthorizedAccessException("You are not permitted to create expenses for this header.");
                }

                // 4️⃣ Calculate total days
                int totalDays = 1;
                if (request.ExpenseLastDate > request.ExpenseDate)
                    totalDays = (request.ExpenseLastDate - request.ExpenseDate).Days + 1;

                // 5️⃣ Calculate Max Allowed Amount based on days
                decimal dailyLimit = 0;
                if (!string.IsNullOrWhiteSpace(header.MaxAllowedAmount) && decimal.TryParse(header.MaxAllowedAmount, out var headerLimit))
                {
                    dailyLimit = headerLimit;
                }

                decimal maxAllowedForPeriod = totalDays * dailyLimit;

                // 6️⃣ Validate entered amount
                if (dailyLimit > 0 && request.Amount > maxAllowedForPeriod)
                {
                    throw new ArgumentException($"Amount ({request.Amount}) exceeds max allowed ({maxAllowedForPeriod}) for {totalDays} day(s).");
                }

                // 7️⃣ Save ExpenseDetails
                var expenseDetails = new ExpenseDetails
                {
                    HeaderId = request.HeaderId,
                    ExpenseDetailsName = request.ExpenseDetailsName,
                    ExpenseDate = request.ExpenseDate,
                    ExpenseLastDate = request.ExpenseLastDate,
                    Amount = request.Amount,
                    Description = request.Description ?? string.Empty,
                    FileName = request.File?.FileName ?? string.Empty,
                    FilePath = filePath,
                    StatusId = statusPendingId,
                    FileType = request.File?.ContentType ?? string.Empty,
                    CompanyId = companyId,
                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow,
                    CustomApproverIds = request.CustomApproverIds,
                    MaxAllowedAmount = maxAllowedForPeriod.ToString() // 🆕 store computed max
                };

                int expenseDetailsId = await _expenseDetailsRepository.CreateExpenseDetailsAsync(expenseDetails);

                // 8️⃣ Resolve Request Type for Expense
                int requestTypeId = await ResolveRequestTypeIdAsync(companyId, "Expense", "EXP");

                // 9️⃣ Create GenericRequest
                var genericReq = await _genericRequestService.CreateGenericRequestAsync(
                    new GenericRequestMasterRequest
                    {
                        RequestTypeId = requestTypeId,
                        ReferenceId= expenseDetailsId,
                        StatusId = statusPendingId,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true
                    });

                // 🔟 Find or Create Approval Rule
                var rules = await _approvalRuleService.GetAllAprovalRuleAsync();
                var approvalRule = rules.FirstOrDefault(r =>
                    r.CompanyId == companyId &&
                    r.RequestType.Equals("Expense", StringComparison.OrdinalIgnoreCase));

                if (approvalRule == null)
                {
                    approvalRule = await _approvalRuleService.CreateApprovalRuleAsync(
                        new ApprovalRuleRequest
                        {
                            RequestType = "Expense",
                            AllowCustomApprover = true
                        });

                    var allRoles = await _roleService.GetAllRolesAsync();
                    var defaultRoles = allRoles.Where(r => r.RoleName == "Finance" || r.RoleName == "Manager").ToList();
                    int seq = 1;
                    foreach (var role in defaultRoles)
                    {
                        await _approvalRuleRoleService.CreateApprovalRuleRoleAsync(
                            new ApprovalRuleRoleRequest
                            {
                                RuleId = approvalRule.RuleId,
                                RoleId = role.RoleID,
                                CompanyId = companyId,
                                SequenceOrder = seq++
                            });
                    }
                }

                // 11️⃣ Get Rule-Role Mappings
                var ruleRoles = await _approvalRuleRoleService.GetAllAprovalRuleAsync();
                var approverRoles = ruleRoles
                    .Where(rr => rr.RuleId == approvalRule.RuleId)
                    .OrderBy(rr => rr.SequenceOrder)
                    .ToList();

                if (!approverRoles.Any())
                    throw new InvalidOperationException("Approval roles not configured for Expense.");

                // 12️⃣ Determine Approvers
                var finalApprovers = new List<int>();
                if (request.CustomApproverIds != null && request.CustomApproverIds.Any())
                {
                    finalApprovers.AddRange(request.CustomApproverIds.Distinct());
                }
                else
                {
                    foreach (var rr in approverRoles)
                    {
                        var employees = await _employeeRoleMappingService.GetEmployeesByRoleAsync(rr.RoleId, companyId);
                        foreach (var emp in employees)
                            finalApprovers.Add(emp.EmployeeId);
                    }
                }

                // 13️⃣ Create ApprovalMaster entries
                foreach (var approverId in finalApprovers.Distinct())
                {
                    await _approvalMasterService.CreateApprovalMaster(new ApprovalMasterRequest
                    {
                        GenericRequestId = genericReq.GenericRequestId,
                        ApproverId = approverId,
                        StatusId = statusPendingId,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true
                    });
                }

                // ✅ Return Response
                return new ExpenseDetailsResponse
                {
                    ExpenseDetailsId = expenseDetailsId,
                    HeaderId = expenseDetails.HeaderId,
                    ExpenseDetailsName = expenseDetails.ExpenseDetailsName,
                    ExpenseDate = expenseDetails.ExpenseDate,
                    ExpenseLastDate = expenseDetails.ExpenseLastDate,
                    Amount = expenseDetails.Amount,
                    Description = expenseDetails.Description,
                    FileName = expenseDetails.FileName,
                    FilePath = expenseDetails.FilePath,
                    FileType = expenseDetails.FileType,
                    CompanyId = expenseDetails.CompanyId,
                    CreatedBy = expenseDetails.CreatedBy,
                    CreatedOn = expenseDetails.CreatedOn,
                    CustomApproverIds = expenseDetails.CustomApproverIds,
                    MaxAllowedAmount = expenseDetails.MaxAllowedAmount // 🆕 include in response
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateExpenseDetailsAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<bool> UpdateExpenseDetailsStatusAsync(int expenseDetailsId, int statusId)
        {
            int companyId = GetCurrentCompanyId();
            await _expenseDetailsRepository.UpdateExpenseStatusAsync(expenseDetailsId, statusId, companyId);
            return true;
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

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue) throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            return userId;
        }
    }
}
