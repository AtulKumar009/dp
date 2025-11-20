using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.StatusMaster;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.AdvancePay;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Interfaces.Expenses;
using HIT.DAL.Interfaces.OD;
using HIT.DAL.Models.ApprovalEngine;
using HIT.DAL.Repositories;
using HIT.DAL.Repositories.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalEngine
{
    public class ApprovalMasterService :IApprovalMasterService
    {
        private readonly IGenericRequestStatusSyncService _statusSyncService;
        private readonly IRequestTypeMasterService _requestTypeMasterService;
        private readonly IApprovalMasterRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IGenericRequestRepository _genericRequestRepository;
        private readonly ITokenHelper _tokenHelper;
        private readonly IEmployeeLeaveRepository _employeeLeaveRepository;
        private readonly IStatusMasterService _statusMasterService;
        private readonly IApprovalRuleRoleRespository _approvalRuleRoleRepository;
        private readonly IRequestTypeMasterRepository _requestTypeMasterRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly IAdvancePaymentRepository _advancePaymentRepository;
        private readonly IOnDutyRepository _onDutyRepository;
        private readonly IExpenseDetailsRepository _expenseDetailsRepository;
        private readonly ILogger<ApprovalMasterService> _logger;

        public ApprovalMasterService(IApprovalMasterRepository repo,
            IGenericRequestRepository genericRequestRepository,
            IEmployeeLeaveRepository employeeLeaveRepository,
             IRequestTypeMasterService requestTypeMasterService,
            IGenericRequestStatusSyncService statusSyncService,
            IApprovalRuleRoleRespository approvalRuleRoleRepository,
            IUserRepository userRepository,
            IRequestTypeMasterRepository requestTypeMasterRepository,
            IEmployeeRoleMappingService employeeRoleMappingService,
            IAdvancePaymentRepository advancePaymentRepository,
            IOnDutyRepository onDutyRepository,
            IExpenseDetailsRepository expenseDetailsRepository,
                IEmployeeRepository employeeRepository,
                ILogger<ApprovalMasterService> logger,
            IStatusMasterService statusMasterService,
            IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _repo = repo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _employeeLeaveRepository = employeeLeaveRepository;
            _genericRequestRepository = genericRequestRepository;
            _statusSyncService = statusSyncService;
            _requestTypeMasterService = requestTypeMasterService;
            _statusMasterService = statusMasterService;
           _approvalRuleRoleRepository = approvalRuleRoleRepository;
            _requestTypeMasterRepository = requestTypeMasterRepository;
            _logger = logger;
            _userRepository = userRepository;
            _employeeRepository = employeeRepository;
            _employeeRoleMappingService = employeeRoleMappingService;
            _advancePaymentRepository = advancePaymentRepository;
            _onDutyRepository = onDutyRepository;
            _expenseDetailsRepository = expenseDetailsRepository;

        }

        public async Task<List<ApprovalMasterWithDetailsResponse>> GetApprovalsByApproversIDAsync(int approverId)
        {
            try
            {
                Console.WriteLine($"[INFO] GetApprovalsByApproversIDAsync called for ApproverId: {approverId}");

                int companyId = GetCurrentCompanyId();
                Console.WriteLine($"[INFO] CompanyId extracted from token: {companyId}");

                var approvals = await _repo.GetApprovalsByApproversIDAsync(approverId, companyId);

                if (approvals == null || !approvals.Any())
                {
                    Console.WriteLine($"[WARNING] No approvals found for ApproverId={approverId}, CompanyId={companyId}");
                    return new List<ApprovalMasterWithDetailsResponse>();
                }

                Console.WriteLine($"[INFO] Repository returned {approvals.Count} records for ApproverId={approverId}");

                var response = approvals.Select(a => new ApprovalMasterWithDetailsResponse
                {
                    ApprovalId = a.ApprovalId,
                    GenericRequestId = a.GenericRequestId,
                    ApproverId = a.ApproverId,
                    StatusId = a.StatusId,
                    Comments = a.Comments,
                    CreatedOn = a.CreatedOn,
                    UpdatedOn = a.UpdatedOn,
                    IsActive = a.IsActive,
                    CompanyId = a.CompanyId,
                    RequestTypeId = a.RequestTypeId,
                    RequestedByEmployeeId = a.RequestedByEmployeeId,
                    RequestTypeName = a.RequestTypeName,
                    RequestTypeCode = a.RequestTypeCode,
                  
                }).ToList();

                Console.WriteLine($"[INFO] Successfully mapped {response.Count} approval records for ApproverId={approverId}");

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalsByApproversIDAsync failed for ApproverId: {approverId}");
                Console.WriteLine($"[ERROR] Exception: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw new Exception("Failed to fetch approvals for the specified approver. Please try again later.", ex);
            }
        }

        private async Task UpdateRequestStatusAsync(int requestTypeId, int? referenceId, int statusId, int companyId)
        {
            if (!referenceId.HasValue)
            {
                Console.WriteLine("[WARN] No ReferenceId found, cannot update request status");
                return;
            }

            var requestTypes = await _requestTypeMasterService.GetAllRequestTypesAsync();
            var requestType = requestTypes.FirstOrDefault(rt => rt.RequestTypeId == requestTypeId);

            if (requestType == null)
            {
                Console.WriteLine($"[ERROR] RequestType not found for RequestTypeId={requestTypeId}");
                return;
            }

            string requestTypeName = requestType.RequestTypeName?.ToLower() ?? "";
            Console.WriteLine($"[INFO] Updating {requestTypeName} status for ReferenceId={referenceId.Value}");

            try
            {
                if (requestTypeName.Contains("leave"))
                {
                    var leaveRequest = await _employeeLeaveRepository.GetEmployeeLeaveByReferenceIdAsync(referenceId.Value, companyId);
                    if (leaveRequest != null)
                    {
                        leaveRequest.Status = statusId;
                        leaveRequest.UpdatedOn = DateTime.UtcNow;
                        await _employeeLeaveRepository.UpdateEmployeeLeaveStatusAsync(leaveRequest);
                        Console.WriteLine($"[SUCCESS] ✅ Updated EmployeeLeave (ID={leaveRequest.ApplyLeaveId}) Status={statusId}");
                    }
                    else
                    {
                        Console.WriteLine($"[WARN] ⚠️ EmployeeLeave not found for ReferenceId={referenceId.Value}");
                    }
                }
                else if (requestTypeName.Contains("advance") || requestTypeName.Contains("payment") || requestTypeName.Contains("loan"))
                {
                    await _advancePaymentRepository.UpdateAdvancePaymentStatusAsync(referenceId.Value, statusId);
                    Console.WriteLine($"[SUCCESS] ✅ Updated AdvancePayment (ID={referenceId.Value}) Status={statusId}");
                }
                else if (requestTypeName.Contains("duty") || requestTypeName.Contains("od"))
                {
                    await _onDutyRepository.UpdateOnDutyStatusAsync(referenceId.Value, statusId);
                    Console.WriteLine($"[SUCCESS] ✅ Updated OnDuty (ID={referenceId.Value}) Status={statusId}");
                }
                else if (requestTypeName.Contains("expense"))
                {
                    await _expenseDetailsRepository.UpdateExpenseStatusAsync(referenceId.Value, statusId, companyId);
                    Console.WriteLine($"[SUCCESS] ✅ Updated Expense (ID={referenceId.Value}) Status={statusId}");
                }
                else
                {
                    Console.WriteLine($"[WARN] ⚠️ Unknown request type: {requestTypeName}. Status not updated.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to update {requestTypeName} status: {ex.Message}");
                throw;
            }
        }

       

        public object MapToTypedApprovalResponse(
    string requestTypeName,
    dynamic approval,
    dynamic entity, // the core business object for the request
    string employeeName,
    string workEmail,
    string approverName,
    string approverEmail)
        {
            switch (requestTypeName.ToLower())
            {
                case "leave":
                    return new LeaveRequestWithApprovalResponse
                    {
                        GenericRequestId = approval.GenericRequestId,
                        ApprovalId = approval.ApprovalId,
                        LeaveName = entity.LeaveName,
                        RequestTypeName = requestTypeName,
                        Reason = entity.Reason,
                        statusId = entity.Status,
                        EmployeeName = employeeName,
                        WorkEmail = workEmail,
                        FromDate = entity.FromDate,
                        ToDate = entity.ToDate,
                        ApprovalStatusId = approval.StatusId,
                        Comments = approval.Comments,
                        CreatedOn = approval.CreatedOn,
                        ApproverName = approverName,
                        ApproverEmail = approverEmail
                    };
                case "onduty":
                    return new OnDutyWithApprovalResponse
                    {
                        GenericRequestId = approval.GenericRequestId,
                        ApprovalId = approval.ApprovalId,
                        InDateTime = entity.InDateTime,
                        OutDateTime = entity.OutDateTime,
                        Latitude = entity.Latitude,
                        Longitude = entity.Longitude,
                        Reason = entity.Reason,
                        StatusId = entity.StatusId,
                        EmployeeName = employeeName,
                        WorkEmail = workEmail,
                        ApprovalStatusId = approval.StatusId,
                        Comments = approval.Comments,
                        CreatedOn = approval.CreatedOn,
                        ApproverName = approverName,
                        ApproverEmail = approverEmail
                    };
                case "advance":
                case "advancepayment":
                    return new AdvancePaymentWithApprovalResponse
                    {
                        GenericRequestId = approval.GenericRequestId,
                        ApprovalId = approval.ApprovalId,
                        AdvancePaymentAmount = entity.AdvancePaymentAmount,
                        AdvancePaymentType = entity.AdvancePaymentType,
                        NoOfInstallments = entity.NoOfInstallments,
                        InstallmentAmount = entity.InstallmentAmount,
                        RepaymentStartDate = entity.RepaymentStartDate,
                        RepaymentMode = entity.RepaymentMode,
                        StatusId = entity.StatusId,
                        EmployeeName = employeeName,
                        WorkEmail = workEmail,
                        Reason = entity.Reason,
                        Comments = entity.Comments,
                        ApprovalStatusId = approval.StatusId,
                        ApproverName = approverName,
                        ApproverEmail = approverEmail,
                        CreatedOn = approval.CreatedOn
                    };
                case "expense":
                    return new ExpenseWithApprovalResponse
                    {
                        GenericRequestId = approval.GenericRequestId,
                        ApprovalId = approval.ApprovalId,
                        ExpenseDetailsName = entity.ExpenseDetailsName,
                        ExpenseDate = entity.ExpenseDate,
                        Amount = entity.Amount,
                        Description = entity.Description,
                        FileName = entity.FileName,
                        StatusId = entity.StatusId,
                        EmployeeName = employeeName,
                        WorkEmail = workEmail,
                        ApprovalStatusId = approval.StatusId,
                        ApproverName = approverName,
                        ApproverEmail = approverEmail,
                        CreatedOn = approval.CreatedOn
                    };
                default:
                    throw new Exception("Unknown or unsupported request type: " + requestTypeName);
            }
        }
        public async Task<UpdateApprovalStatusResponse> UpdateApprovalStatusAsync(int approvalId, UpdateApprovalStatusRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                Console.WriteLine($"[INFO] Starting UpdateApprovalStatusAsync for ApprovalId={approvalId}, CompanyId={companyId}, StatusId={request.StatusId}");

                // 1️⃣ Fetch current approval
                var approval = await _repo.GetApprovalMasterByIdAsync(approvalId, companyId);
                if (approval == null)
                {
                    Console.WriteLine($"[WARN] Approval not found: ApprovalId={approvalId}");
                    throw new KeyNotFoundException($"Approval ID {approvalId} not found.");
                }
                Console.WriteLine($"[DEBUG] Approval fetched: ApprovalId={approval.ApprovalId}, GenericRequestId={approval.GenericRequestId}, ApproverId={approval.ApproverId}");

                // 2️⃣ Fetch all approvals for the same request
                var approvals = await _repo.GetApprovalsByGenericRequestIdAsync(approval.GenericRequestId, companyId);
                Console.WriteLine($"[DEBUG] Total approvals in chain: {approvals.Count}");

                // 3️⃣ Fetch status info
                var statuses = await _statusMasterService.GetAllStatusByAsync();
                var currentStatusName = statuses.FirstOrDefault(s => s.StatusId == request.StatusId)?.StatusName ?? "Unknown";
                var pendingStatusId = statuses.FirstOrDefault(s => s.StatusName.Contains("Pending", StringComparison.OrdinalIgnoreCase))?.StatusId ?? 1;
                var blockedStatusId = statuses.FirstOrDefault(s => s.StatusName.Contains("Blocked", StringComparison.OrdinalIgnoreCase))?.StatusId ?? request.StatusId;
                var approvedStatusId = statuses.FirstOrDefault(s => s.StatusName.Contains("Approved", StringComparison.OrdinalIgnoreCase))?.StatusId ?? 2;
                var rejectedStatusId = statuses.FirstOrDefault(s => s.StatusName.Contains("Rejected", StringComparison.OrdinalIgnoreCase))?.StatusId ?? 3;

                Console.WriteLine($"[DEBUG] CurrentStatusName={currentStatusName}, PendingStatusId={pendingStatusId}, BlockedStatusId={blockedStatusId}");

                // 4️⃣ Fetch generic request
                var genericRequest = await _genericRequestRepository.GetGenericRequestByIdAsync(approval.GenericRequestId, companyId);
                if (genericRequest == null)
                {
                    Console.WriteLine($"[ERROR] GenericRequest not found: GenericRequestId={approval.GenericRequestId}");
                    throw new Exception("Generic request not found.");
                }
                Console.WriteLine($"[INFO] GenericRequest fetched: GenericRequestId={genericRequest.GenericRequestId}, RequestTypeId={genericRequest.RequestTypeId}, ReferenceId={genericRequest.ReferenceId}");

                // 5️⃣ Check if approver is User (Admin/SuperAdmin) or Employee
                var approverUser = await _userRepository.GetByIdAsync(approval.ApproverId);
                var approverEmployee = approverUser == null ? await _employeeRepository.GetByIdAsync(approval.ApproverId) : null;

                bool isAdminApprover = approverUser != null;
                string approverName = approverUser?.Name ?? approverEmployee?.FullName ?? approval.ApproverId.ToString();

                Console.WriteLine($"[INFO] Approver Type: {(isAdminApprover ? "User (Admin)" : "Employee")}, Name: {approverName}");

                // 6️⃣ Update current approval
                approval.StatusId = request.StatusId;
                approval.Comments = request.Comments;
                approval.UpdatedOn = DateTime.UtcNow;
                await _repo.UpdateApprovalMasterAsync(approval);
                Console.WriteLine($"[INFO] Updated ApprovalId={approval.ApprovalId} with StatusId={approval.StatusId}");

                string message = "";

                // 7️⃣ If Admin/User approves → Auto-approve all and complete
                if (isAdminApprover)
                {
                    Console.WriteLine("[INFO] Admin override detected → bypassing approval chain");

                    // 🔥 Unified override comment
                    string overrideComment =
                        $"Overridden by higher authority {approverName} (ID: {approval.ApproverId})";

                    if (currentStatusName.Contains("Approve", StringComparison.OrdinalIgnoreCase))
                    {
                        // Auto-approve ALL pending approvals in the chain
                        foreach (var pendingApproval in approvals.Where(a =>
                            a.StatusId == pendingStatusId && a.ApprovalId != approvalId))
                        {
                            pendingApproval.StatusId = approvedStatusId;
                            pendingApproval.Comments = overrideComment;  // 🔥 updated
                            pendingApproval.UpdatedOn = DateTime.UtcNow;

                            await _repo.UpdateApprovalMasterAsync(pendingApproval);
                            Console.WriteLine($"[DEBUG] Auto-approved ApprovalId={pendingApproval.ApprovalId}");
                        }

                        // ✅ Update GenericRequest status
                        genericRequest.StatusId = approvedStatusId;
                        genericRequest.UpdatedOn = DateTime.UtcNow;
                        await _genericRequestRepository.UpdateGenericRequestAsync(genericRequest);

                        // ✅ Call dynamic helper to update underlying request status
                        await UpdateRequestStatusAsync(
                            genericRequest.RequestTypeId,
                            genericRequest.ReferenceId,
                            approvedStatusId,
                            companyId);

                        message = $"Admin {approverName} approved. All pending approvals auto-completed.";
                    }
                    else if (currentStatusName.Contains("Reject", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (var pendingApproval in approvals.Where(a =>
                            a.StatusId == pendingStatusId && a.ApprovalId != approvalId))
                        {
                            pendingApproval.StatusId = blockedStatusId;
                            pendingApproval.Comments = overrideComment; // 🔥 updated
                            pendingApproval.UpdatedOn = DateTime.UtcNow;

                            await _repo.UpdateApprovalMasterAsync(pendingApproval);
                            Console.WriteLine($"[DEBUG] Blocked ApprovalId={pendingApproval.ApprovalId}");
                        }

                        // ✅ Update GenericRequest status and underlying request
                        genericRequest.StatusId = rejectedStatusId;
                        genericRequest.UpdatedOn = DateTime.UtcNow;
                        await _genericRequestRepository.UpdateGenericRequestAsync(genericRequest);

                        await UpdateRequestStatusAsync(
                            genericRequest.RequestTypeId,
                            genericRequest.ReferenceId,
                            rejectedStatusId,
                            companyId);

                        message = $"Admin {approverName} rejected. All pending approvals blocked.";
                    }


                    return new UpdateApprovalStatusResponse
                    {
                        ApprovalId = approvalId,
                        StatusId = request.StatusId,
                        StatusName = currentStatusName,
                        ApproverName = approverName,
                        ActionTaken = currentStatusName,
                        Message = message
                    };
                }

                // 8️⃣ Employee approval → Follow sequence rules
                Console.WriteLine("[INFO] Employee approval detected → following approval chain rules");

                // Fetch approval rule by request type
                var rule = await _approvalRuleRoleRepository.GetRuleByRequestTypeAsync(genericRequest.RequestTypeId, companyId);
                if (rule == null)
                {
                    Console.WriteLine($"[WARN] No approval rule found for RequestTypeId={genericRequest.RequestTypeId}");
                    throw new Exception("Approval rule not found for this request type.");
                }
                Console.WriteLine($"[DEBUG] Rule fetched: RuleId={rule.RuleId}");

                // Fetch all roles in this rule
                var ruleRoles = await _approvalRuleRoleRepository.GetRuleRolesByRuleIdAsync(rule.RuleId, companyId);
                foreach (var r in ruleRoles)
                    Console.WriteLine($"[DEBUG] RuleRole: Sequence={r.SequenceOrder}, RoleId={r.RoleId}, CanOverrideLowerRoles={r.CanOverrideLowerRoles}");

                // Get employee's role from EmployeeRoleMapping
                var employeeRoleMappings = await _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeAsync();
                var employeeRoleMapping = employeeRoleMappings.FirstOrDefault(m =>
                    m.EmployeeId == approval.ApproverId && m.CompanyId == companyId);

                if (employeeRoleMapping == null)
                {
                    Console.WriteLine($"[ERROR] Employee (ID={approval.ApproverId}) has no role mapping");
                    throw new Exception($"Employee (ID: {approval.ApproverId}) does not have a role assigned.");
                }

                int approverRoleId = employeeRoleMapping.RoleId;
                Console.WriteLine($"[INFO] Employee RoleId={approverRoleId}");

                // Find current approver sequence in rule roles
                var currentRole = ruleRoles.FirstOrDefault(r => r.RoleId == approverRoleId);
                if (currentRole == null)
                {
                    Console.WriteLine($"[WARN] Current approver role (RoleId={approverRoleId}) not in rule roles");
                    throw new Exception($"Approver's role (RoleId: {approverRoleId}) is not part of the approval rule for this request type.");
                }
                int currentSeq = currentRole.SequenceOrder;
                Console.WriteLine($"[INFO] Current approver sequence: {currentSeq}");

                // 9️⃣ Handle rejection → block higher-level approvals
                if (currentStatusName.Contains("Reject", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("[INFO] Status is Reject → blocking higher-level approvals");

                    foreach (var next in approvals.Where(a => a.StatusId == pendingStatusId && a.ApprovalId != approvalId))
                    {
                        var nextEmployeeMapping = employeeRoleMappings.FirstOrDefault(m => m.EmployeeId == next.ApproverId && m.CompanyId == companyId);
                        if (nextEmployeeMapping != null)
                        {
                            var nextRole = ruleRoles.FirstOrDefault(r => r.RoleId == nextEmployeeMapping.RoleId);
                            if (nextRole != null && nextRole.SequenceOrder > currentSeq)
                            {
                                next.StatusId = blockedStatusId;
                                next.Comments = $"Auto-blocked after rejection by {approverName} (ID: {approval.ApproverId})";
                                next.UpdatedOn = DateTime.UtcNow;
                                await _repo.UpdateApprovalMasterAsync(next);
                                Console.WriteLine($"[DEBUG] Blocked ApprovalId={next.ApprovalId}");
                            }
                        }
                    }

                    // ✅ Update GenericRequest and entity status
                    genericRequest.StatusId = rejectedStatusId;
                    genericRequest.UpdatedOn = DateTime.UtcNow;
                    await _genericRequestRepository.UpdateGenericRequestAsync(genericRequest);

                    await UpdateRequestStatusAsync(genericRequest.RequestTypeId, genericRequest.ReferenceId, rejectedStatusId, companyId);

                    message = $"Rejected by {approverName}. Higher-level approvals blocked.";
                }
                // 🔟 Handle approval → forward to next approver OR finalize
                else if (currentStatusName.Contains("Approve", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("[INFO] Status is Approve → checking for next approver");

                    ApprovalMasterModel nextApproval = null;
                    foreach (var next in approvals.Where(a => a.StatusId == pendingStatusId && a.ApprovalId != approvalId))
                    {
                        var nextEmployeeMapping = employeeRoleMappings.FirstOrDefault(m => m.EmployeeId == next.ApproverId && m.CompanyId == companyId);
                        if (nextEmployeeMapping != null)
                        {
                            var nextRole = ruleRoles.FirstOrDefault(r => r.RoleId == nextEmployeeMapping.RoleId);
                            if (nextRole != null && nextRole.SequenceOrder > currentSeq)
                            {
                                nextApproval = next;
                                break;
                            }
                        }
                    }

                    if (nextApproval != null)
                    {
                        nextApproval.StatusId = pendingStatusId;
                        nextApproval.Comments = "Awaiting your approval.";
                        nextApproval.UpdatedOn = DateTime.UtcNow;
                        await _repo.UpdateApprovalMasterAsync(nextApproval);
                        Console.WriteLine($"[DEBUG] Next ApprovalId={nextApproval.ApprovalId} activated");
                        message = $"Approved by {approverName}. Forwarded to next approver.";
                    }
                    else
                    {
                        // ✅ No next approver = FINAL APPROVAL
                        Console.WriteLine("[INFO] No next approver → final approval");

                        genericRequest.StatusId = approvedStatusId;
                        genericRequest.UpdatedOn = DateTime.UtcNow;
                        await _genericRequestRepository.UpdateGenericRequestAsync(genericRequest);

                        await UpdateRequestStatusAsync(genericRequest.RequestTypeId, genericRequest.ReferenceId, approvedStatusId, companyId);

                        message = $"Final approval completed by {approverName}.";
                    }
                }

                // 11️⃣ Handle lower-level override if allowed
                if (currentRole.CanOverrideLowerRoles)
                {
                    Console.WriteLine("[INFO] Override allowed → updating lower-level approvals");

                    foreach (var lower in approvals.Where(a => a.StatusId == pendingStatusId && a.ApprovalId != approvalId))
                    {
                        var lowerEmployeeMapping = employeeRoleMappings.FirstOrDefault(m => m.EmployeeId == lower.ApproverId && m.CompanyId == companyId);
                        if (lowerEmployeeMapping != null)
                        {
                            var lowerRole = ruleRoles.FirstOrDefault(r => r.RoleId == lowerEmployeeMapping.RoleId);
                            if (lowerRole != null && lowerRole.SequenceOrder < currentSeq)
                            {
                                lower.StatusId = request.StatusId;
                                lower.Comments = $"Overridden by higher authority {approverName} (ID: {approval.ApproverId})";
                                lower.UpdatedOn = DateTime.UtcNow;
                                await _repo.UpdateApprovalMasterAsync(lower);
                                Console.WriteLine($"[DEBUG] Overridden ApprovalId={lower.ApprovalId}");
                            }
                        }
                    }
                    message += " Override applied to lower-level approvals.";
                }

                Console.WriteLine($"[INFO] UpdateApprovalStatusAsync completed for ApprovalId={approvalId}");
                return new UpdateApprovalStatusResponse
                {
                    ApprovalId = approvalId,
                    StatusId = request.StatusId,
                    StatusName = currentStatusName,
                    ApproverName = approverName,
                    ActionTaken = currentStatusName,
                    Message = message.Trim()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateApprovalStatusAsync: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
                throw;
            }
        }




        public async Task<List<ApprovalMasterWithDetailsResponse>> GetApprovalsByEmployeeIdAsync(int employeeId)
        {
            try
            {
                Console.WriteLine($"[INFO] GetApprovalsByEmployeeIdAsync called for EmployeeId: {employeeId}");

                int companyId = GetCurrentCompanyId();
                Console.WriteLine($"[INFO] CompanyId extracted from token: {companyId}");

                var approvals = await _repo.GetApprovalsByEmployeeIdAsync(employeeId, companyId);

                Console.WriteLine($"[INFO] Repository returned {approvals?.Count ?? 0} records");

                if (approvals == null || !approvals.Any())
                {
                    Console.WriteLine($"[WARNING] No approvals found for EmployeeId: {employeeId}, CompanyId: {companyId}");
                    return new List<ApprovalMasterWithDetailsResponse>();
                }

                var response = approvals.Select(MapToDetailsResponse).ToList();
                Console.WriteLine($"[INFO] Successfully mapped {response.Count} approval records");

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalsByEmployeeIdAsync failed for EmployeeId: {employeeId}");
                Console.WriteLine($"[ERROR] Exception: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                throw;
            }
        }


        private ApprovalMasterWithDetailsResponse MapToDetailsResponse(ApprovalMasterWithDetailsModel model)
        {
            return new ApprovalMasterWithDetailsResponse
            {
                ApprovalId = model.ApprovalId,
                GenericRequestId = model.GenericRequestId,
                ApproverId = model.ApproverId,
                StatusId = model.StatusId,
                Comments = model.Comments,
                CreatedOn = model.CreatedOn,
                UpdatedOn = model.UpdatedOn,
                IsActive = model.IsActive,
                CompanyId = model.CompanyId,
                RequestTypeId = model.RequestTypeId,
                RequestedByEmployeeId = model.RequestedByEmployeeId,
                RequestTypeName = model.RequestTypeName,
                RequestTypeCode = model.RequestTypeCode
            };
        }
        public async Task<List<ApprovalMasterResponse>> GetApprovalsByRequestTypeAsync(int requestTypeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var approvals = await _repo.GetApprovalsByRequestTypeAsync(requestTypeId, companyId);
                return approvals?.Select(MapToResponse).ToList() ?? new List<ApprovalMasterResponse>();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                throw;
            }
        }
        public async Task<ApprovalMasterResponse> CreateApprovalMaster(ApprovalMasterRequest request)
        {

            try
            {
                int companyId = GetCurrentCompanyId();
                var model = new DAL.Models.ApprovalEngine.ApprovalMasterModel
                {
                    GenericRequestId = request.GenericRequestId,
                    ApproverId = request.ApproverId,
                    StatusId = request.StatusId,
                    Comments = request.Comments,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    CompanyId = companyId
                };
                var ApprovalId = await _repo.CreateApprovalMasterAsync(model);

                return new ApprovalMasterResponse
                {
                    ApprovalId = ApprovalId,
                    GenericRequestId = request.GenericRequestId,
                    ApproverId = request.ApproverId,
                    StatusId = request.StatusId,
                    Comments = request.Comments,
                    CreatedOn = request.CreatedOn,
                    IsActive = request.IsActive,
                    CompanyId = companyId
                };
            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw; // rethrow so middleware can return 500
            }
        }

       
        public async Task<List<ApprovalMasterResponse>> GetAllApprovalMasters()
        {
            try
            {
                var approvalMaster = await _repo.GetAllApprovalMastersAsync();
                return approvalMaster?.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }
        public async Task<List<OnDutyWithApprovalResponse>> GetAllOnDutyRequestsByApproverIdAsync(int approverId)
        {
            _logger.LogInformation("[START] GetAllOnDutyRequestsByApproverIdAsync started for ApproverId={ApproverId}", approverId);

            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("[INFO] Retrieved CompanyId={CompanyId} for ApproverId={ApproverId}", companyId, approverId);

                _logger.LogInformation("[INFO] Fetching OnDuty requests from repository for ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);
                var detailedRequests = await _repo.GetAllOnDutyRequestsByApproverIdAsync(approverId, companyId);

                if (detailedRequests == null || !detailedRequests.Any())
                {
                    _logger.LogWarning("[WARN] No OnDuty requests found for ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);
                    return new List<OnDutyWithApprovalResponse>();
                }

                _logger.LogInformation("[INFO] Retrieved {Count} OnDuty requests from repository for ApproverId={ApproverId}", detailedRequests.Count(), approverId);

                // 🔹 Inline mapping from Model → Response DTO
                var responseList = detailedRequests.Select(x => new OnDutyWithApprovalResponse
                {
                    GenericRequestId = x.GenericRequestId,
                    ApprovalId = x.ApprovalId,
                    InDateTime = x.FromDate,
                    OutDateTime = x.ToDate,
                    Reason = x.Remarks,
                    StatusId = x.StatusId,
                    EmployeeName = x.EmployeeName,
                    WorkEmail = x.WorkEmail,
                    ApprovalStatusId = x.ApprovalStatusId,
                    Comments = x.Comments,
                    CreatedOn = x.CreatedOn,
                    ApproverName = x.ApproverName,
                    ApproverEmail = x.ApproverEmail
                }).ToList();

                _logger.LogInformation("[INFO] Successfully mapped {Count} OnDuty requests to response model for ApproverId={ApproverId}", responseList.Count, approverId);

                foreach (var item in responseList)
                {
                    _logger.LogDebug("[DATA] RequestId={RequestId}, Employee={EmployeeName}, Status={StatusId}, In={InDateTime}, Out={OutDateTime}",
                        item.GenericRequestId, item.EmployeeName, item.StatusId, item.InDateTime, item.OutDateTime);
                }

                _logger.LogInformation("[SUCCESS] Completed GetAllOnDutyRequestsByApproverIdAsync for ApproverId={ApproverId} with {Count} records", approverId, responseList.Count);
                return responseList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Exception in GetAllOnDutyRequestsByApproverIdAsync for ApproverId={ApproverId}", approverId);
                throw;
            }
            finally
            {
                _logger.LogInformation("[END] GetAllOnDutyRequestsByApproverIdAsync finished for ApproverId={ApproverId}", approverId);
            }
        }




        public async Task<List<AdvancePaymentRequestWithApprovalResponse>> GetAllAdvancePaymentRequestsByApproverIdAsync(int approverId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                Console.WriteLine($"[DEBUG] Starting Advance Payment fetch | CompanyId={companyId}, ApproverId={approverId}");
                _logger.LogInformation("[INFO] Fetching Advance Payment requests for ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);

                // 🔹 Step 1: Fetch data from repo
                var detailedRequests = await _repo.GetAllAdvancePaymentRequestsByApproverIdAsync(approverId, companyId);

                // 🔹 Step 2: Check result and log details
                if (detailedRequests == null)
                {
                    Console.WriteLine("[WARN] Repository returned NULL!");
                    _logger.LogWarning("[WARN] No Advance Payment records found for ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);
                    return new List<AdvancePaymentRequestWithApprovalResponse>();
                }

                int count = detailedRequests.Count();
                Console.WriteLine($"[DEBUG] Retrieved {count} Advance Payment records from repository.");

                int index = 1;
                foreach (var req in detailedRequests)
                {
                    Console.WriteLine($"[DEBUG] Record #{index++}: " +
                        $"GenericRequestId={req.GenericRequestId}, " +
                        $"ApprovalId={req.ApprovalId}, " +
                        $"AdvancePaymentAmount={req.AdvancePaymentAmount}, " +
                        $"AdvancePaymentType={req.AdvancePaymentType}, " +
                        $"EmployeeName={req.EmployeeName}, " +
                        $"RepaymentStartDate={req.RepaymentStartDate:yyyy-MM-dd}, " +
                        $"BalanceAmount={req.BalanceAmount}, " +
                        $"ApproverName={req.ApproverName}");
                }

                // 🔹 Step 3: Map Model → DTO
                var responses = detailedRequests.Select(req => new AdvancePaymentRequestWithApprovalResponse
                {
                    GenericRequestId = req.GenericRequestId,
                    ApprovalId = req.ApprovalId,
                    RequestTypeName = req.RequestTypeName,
                    StatusId = req.StatusId,
                    Reason = req.Reason,
                    EmployeeName = req.EmployeeName,
                    WorkEmail = req.WorkEmail,
                    AdvancePaymentAmount = req.AdvancePaymentAmount,
                    AdvancePaymentType = req.AdvancePaymentType,
                    NoOfInstallments = req.NoOfInstallments,
                    InstallmentAmount = req.InstallmentAmount,
                    RepaymentStartDate = req.RepaymentStartDate,
                    RepaymentEndDate = req.RepaymentEndDate,
                    AmountRepaid = req.AmountRepaid,
                    BalanceAmount = req.BalanceAmount,
                    IsFullyRepaid = req.IsFullyRepaid,
                    RepaymentMode = req.RepaymentMode,
                    ApprovalStatusId = req.ApprovalStatusId,
                    Comments = req.Comments,
                    CreatedOn = req.CreatedOn,
                    ApproverName = req.ApproverName,
                    ApproverEmail = req.ApproverEmail
                }).ToList();

                Console.WriteLine($"[DEBUG] Mapping complete | Total responses: {responses.Count}");
                _logger.LogInformation("[INFO] Successfully mapped {Count} Advance Payment records for ApproverId={ApproverId}", responses.Count, approverId);

                return responses;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in GetAllAdvancePaymentRequestsByApproverIdAsync: {ex.Message}");
                _logger.LogError(ex, "[ERROR] Failed to fetch Advance Payment requests for ApproverId={ApproverId}", approverId);

                // Optional: Breakpoint during local debugging
                System.Diagnostics.Debugger.Break();

                throw;
            }
        }


        public async Task<List<ExpenseWithApprovalResponse>> GetAllExpenseRequestsByApproverIdAsync(int approverId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                _logger.LogInformation("[INFO] Starting GetAllExpenseRequestsByApproverIdAsync | ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);

                // Step 1️⃣: Fetch raw data from repository
                var detailedRequests = await _repo.GetAllExpenseRequestsByApproverIdAsync(approverId, companyId);

                if (detailedRequests == null || !detailedRequests.Any())
                {
                    _logger.LogWarning("[WARN] No expense requests found for ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);
                    return new List<ExpenseWithApprovalResponse>();
                }

                // Step 2️⃣: Map to DTOs
                var responses = detailedRequests.Select(req => new ExpenseWithApprovalResponse
                {
                    GenericRequestId = req.GenericRequestId,
                    ApprovalId = req.ApprovalId,
                    ExpenseDetailsName = req.ExpenseDetailsName,
                    ExpenseDate = req.ExpenseDate,
                    Amount = req.Amount,
                    Description = req.Description,
                    FileName = req.FileName,
                    StatusId = req.StatusId,
                    EmployeeName = req.EmployeeName,
                    WorkEmail = req.WorkEmail,
                    ApprovalStatusId = req.ApprovalStatusId,
                    ApproverName = req.ApproverName,
                    ApproverEmail = req.ApproverEmail,
                    CreatedOn = req.CreatedOn
                }).ToList();

                _logger.LogInformation("[INFO] Successfully fetched and mapped {Count} expense requests for ApproverId={ApproverId}", responses.Count, approverId);

                // Step 3️⃣: Debug log for dev builds
#if DEBUG
                int index = 1;
                foreach (var res in responses)
                {
                    Console.WriteLine($"[DEBUG] #{index++}: {res.ExpenseDetailsName} | {res.Amount:C} | StatusId={res.StatusId} | Employee={res.EmployeeName} | Approver={res.ApproverName}");
                }
#endif

                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Exception in GetAllExpenseRequestsByApproverIdAsync | ApproverId={ApproverId}", approverId);
                throw; // Preserve stack trace
            }
        }


        private LeaveRequestWithApprovalResponse ModelToResponse(LeaveRequestWithApprovalModel lr)
        {
            return new LeaveRequestWithApprovalResponse
            {
                GenericRequestId = lr.GenericRequestId,
                ApprovalId = lr.ApprovalId,
                LeaveName = lr.LeaveName,
                RequestTypeName = lr.RequestTypeName,
                statusId = lr.StatusId,
                Reason = lr.Reason,
                EmployeeName = lr.EmployeeName,
                WorkEmail = lr.WorkEmail,
                FromDate = lr.FromDate,
                ToDate = lr.ToDate,
                ApprovalStatusId = lr.ApprovalStatusId,
                Comments = lr.Comments,
                CreatedOn = lr.CreatedOn,
                ApproverName = lr.ApproverName,
                ApproverEmail = lr.ApproverEmail
            };
        }
        public async Task<List<LeaveRequestWithApprovalResponse>> GetAllLeaveRequestsByEmployeeIdAsync(int approverId)
        {
            int companyId = GetCurrentCompanyId();
            // Assuming this fetches detailed data including company info etc.
            var detailedLeaveRequests = await _repo.GetAllLeaveRequestsByApproverIdForLeaveAsync(approverId , companyId);

            // Map or project the detailed model to response DTO
            var responseList = detailedLeaveRequests.Select(lr => new LeaveRequestWithApprovalResponse
            {
                GenericRequestId = lr.GenericRequestId,
                ApprovalId = lr.ApprovalId,
                LeaveName = lr.LeaveName,
                RequestTypeName = lr.RequestTypeName,
                statusId = lr.StatusId,
                Reason = lr.Reason,
                EmployeeName = lr.EmployeeName,
                WorkEmail = lr.WorkEmail,
                FromDate = lr.FromDate,
                ToDate = lr.ToDate,
                ApprovalStatusId = lr.ApprovalStatusId,
                Comments = lr.Comments,
                CreatedOn = lr.CreatedOn,
                ApproverName = lr.ApproverName,
                ApproverEmail = lr.ApproverEmail
            }).ToList();

            return responseList;
        }
        public async Task<List<ApprovalMasterFullResponse>> GetAllApprovalMastersByCompany()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Step 1: Get all related tables
                var approvals = await _repo.GetAllApprovalMastersByCompanyAsync(companyId);
                var genericRequests = await _genericRequestRepository.GetAllGenericRequestsByCompanyAsync(companyId);
                var requestTypes = await _requestTypeMasterService.GetAllRequestTypesAsync();

                // Step 2: Join across the three tables
                var responseList =
                    (from approval in approvals
                     join request in genericRequests
                         on approval.GenericRequestId equals request.GenericRequestId
                     join reqType in requestTypes
                         on request.RequestTypeId equals reqType.RequestTypeId
                     select new ApprovalMasterFullResponse
                     {
                         // 🔹 From ApprovalMaster
                         ApprovalId = approval.ApprovalId,
                         GenericRequestId = approval.GenericRequestId,
                         ApproverId = approval.ApproverId,
                         StatusId = approval.StatusId,
                         CompanyId = approval.CompanyId,
                         Comments = approval.Comments,
                         CreatedOn = approval.CreatedOn,
                         UpdatedOn = approval.UpdatedOn,
                         IsActive = approval.IsActive,

                         // 🔹 From RequestTypeMaster
                         RequestTypeId = reqType.RequestTypeId,
                         RequestTypeName = reqType.RequestTypeName,
                         RequestTypeCode = reqType.RequestTypeCode,

                         // 🔹 From GenericRequestMaster
                         ReferenceId = request.ReferenceId,
                         EmployeeId = request.EmployeeId,
                         RequestCreatedOn = request.CreatedOn,
                         RequestUpdatedOn = request.UpdatedOn,
                         RequestIsActive = request.IsActive
                     }).ToList();

                return responseList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EXCEPTION] {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"[INNER] {ex.InnerException.Message}");
                throw;
            }
        }



        private ApprovalMasterResponse MapToResponse(ApprovalMasterModel model)
        {
            return new ApprovalMasterResponse
            {
                ApprovalId = model.ApprovalId,
                GenericRequestId = model.GenericRequestId,
                ApproverId = model.ApproverId,
                StatusId = model.StatusId,
                Comments = model.Comments,
                CreatedOn = model.CreatedOn,
                IsActive = model.IsActive,
                CompanyId = model.CompanyId
            };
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
    }
}
