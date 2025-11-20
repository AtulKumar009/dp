using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.StatusMaster;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.DTOs.ApprovalMaster;
using HIT.Common.DTOs.EmployeeLeave;
using HIT.Common.DTOs.RoleListMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApplyLeave;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.EmployeeLeave
{
    public class EmployeeLeaveService : IEmployeeLeaveService
    {
        private readonly IEmployeeLeaveRepository _employeeLeaveRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IGenericRequestService _genericRequestService;
        private readonly IApprovalMasterService _approvalMasterService;
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly IApprovalRuleService _approvalRuleService;
        private readonly IApprovalRuleRoleService _approvalRuleRoleService;
        private readonly IRequestTypeMasterService _requestTypeMasterService;
        private readonly IStatusMasterService _statusMasterService;
        private readonly IEmployeeLeaveAllocationService _employeeLeaveAllocationService;
        private readonly ILogger<EmployeeLeaveService> _logger;

        public EmployeeLeaveService(
            IEmployeeLeaveRepository employeeLeaveRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IGenericRequestService genericRequestService,
            IApprovalMasterService approvalMasterService,
            IEmployeeRoleMappingService employeeRoleMappingService,
            IEmployeeLeaveAllocationService employeeLeaveAllocationService,
            IApprovalRuleService approvalRuleService,
            IApprovalRuleRoleService approvalRuleRoleService,
            IRequestTypeMasterService requestTypeMasterService,
            IStatusMasterService statusMasterService,
            ILogger<EmployeeLeaveService> logger
        )
        {
            _employeeLeaveRepository = employeeLeaveRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _genericRequestService = genericRequestService;
            _employeeLeaveAllocationService = employeeLeaveAllocationService;
            _approvalMasterService = approvalMasterService;
            _employeeRoleMappingService = employeeRoleMappingService;
            _approvalRuleService = approvalRuleService;
            _approvalRuleRoleService = approvalRuleRoleService;
            _requestTypeMasterService = requestTypeMasterService;
            _statusMasterService = statusMasterService;
            _logger = logger;
        }

      
        public async Task<List<EmployeeLeaveResponse>> GetAllEmployeeApplyLeavesById(int applyLeaveId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var leaves = await _employeeLeaveRepository.GetAllEmployeeApplyLeaveBYIdAsync(applyLeaveId, companyId);
                return leaves?.Select(MapToResponse).ToList() ?? new List<EmployeeLeaveResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetAllEmployeeApplyLeavesById failed for ApplyLeaveId: {applyLeaveId} ");
                throw;
            }
        }
        public async Task<EmployeeLeaveResponse> CreateEmployeeApplyLeave(EmployeeLeaveRequest request)
        {
            try
            {
                // Basic validation
                if (string.IsNullOrWhiteSpace(request.LeaveName))
                    throw new ArgumentException("Leave name is required.");

                int companyId = GetCurrentCompanyId();
                int currentUserId = GetCurrentUserId();

                // ========== 0. Check Leave Availability ==========
                var allocations = await _employeeLeaveAllocationService.GetAllocationsByEmployeeAsync(request.EmployeeId);
                var allocation = allocations.FirstOrDefault(a => a.LeaveTypeId == request.LeaveTypeId && a.Year == request.FromDate.Year);

                if (allocation == null || allocation.LeavesRemaining <= 0)
                {
                    throw new InvalidOperationException(
                        $"Sorry, you do not have any remaining '{request.LeaveName}' leaves for the year {request.FromDate.Year}."
                    );
                }

                // ========== 1. Decrement remaining leaves ==========
                int leaveDays = (int)(request.ToDate - request.FromDate).TotalDays + 1; // Inclusive
                allocation.LeavesTaken += leaveDays;
                allocation.LeavesRemaining -= leaveDays;
                if (allocation.LeavesRemaining < 0) allocation.LeavesRemaining = 0;

                // Map to update DTO
                var updateRequest = new EmployeeLeaveAllocationUpdateRequest
                {
                    AllocationId = allocation.AllocationId,
                    EmployeeId = allocation.EmployeeId,
                    LeaveTypeId = allocation.LeaveTypeId,
                    TotalLeavesAllocated = allocation.TotalLeavesAllocated,
                    LeavesTaken = allocation.LeavesTaken,
                    LeavesRemaining = allocation.LeavesRemaining,
                    Year = allocation.Year,
                    IsActive = allocation.IsActive
                };

                // Persist updated allocation
                await _employeeLeaveAllocationService.UpdateAllocationAsync(updateRequest);

                _logger.LogInformation("[INFO] Updated allocation for EmployeeId {EmployeeId}, LeaveTypeId {LeaveTypeId}: LeavesRemaining={LeavesRemaining}",
                    allocation.EmployeeId, allocation.LeaveTypeId, allocation.LeavesRemaining);

                // ========== 2. Continue with original leave creation logic ==========
                int pendingStatusId = await GetStatusIdAsync("Pending");

                var leaveEntity = new EmployeeLeaveMaster
                {
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    LeaveTypeId = request.LeaveTypeId,
                    LeaveName = request.LeaveName,
                    LeaveCode = request.LeaveCode,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    Reason = request.Reason,
                    Status = pendingStatusId,
                    SubmittedBy = currentUserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow
                };

                int applyLeaveId = await _employeeLeaveRepository.CreateEmployeeApplyLeaveAsync(leaveEntity);
                _logger.LogInformation($"[INFO] ✅ Created EmployeeLeave with ApplyLeaveId: {applyLeaveId}");

                if (request.CustomApproverIds != null && request.CustomApproverIds.Any())
                {
                    foreach (var approverId in request.CustomApproverIds.Distinct())
                        await _employeeLeaveRepository.AddApproverMappingAsync(applyLeaveId, approverId);
                }

                int requestTypeId = await ResolveRequestTypeIdAsync(companyId, "Leave", "LEAVE");
                var genericReq = await _genericRequestService.CreateGenericRequestAsync(new GenericRequestMasterRequest
                {
                    RequestTypeId = requestTypeId,
                    StatusId = pendingStatusId,
                    ReferenceId = applyLeaveId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                });

                // Determine approvers and create approval records (original logic intact)
                var rules = await _approvalRuleService.GetAllAprovalRuleAsync();
                var leaveRule = rules.FirstOrDefault(r => r.CompanyId == companyId &&
                                string.Equals(r.RequestType, "Leave", StringComparison.OrdinalIgnoreCase));

                var finalApproverIdsOrdered = new List<(int approverId, int sequence)>();
                if (leaveRule.AllowCustomApprover && request.CustomApproverIds?.Any() == true)
                {
                    int seq = 1;
                    foreach (var approverId in request.CustomApproverIds.Distinct())
                        finalApproverIdsOrdered.Add((approverId, seq++));
                }
                else
                {
                    var ruleRoles = await _approvalRuleRoleService.GetAllAprovalRuleAsync();
                    var rolesForRule = ruleRoles.Where(x => x.CompanyId == companyId && x.RuleId == leaveRule.RuleId)
                                                .OrderBy(x => x.SequenceOrder).ToList();
                    var roleMappings = await _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeAsync();

                    foreach (var rr in rolesForRule)
                    {
                        var approversInRole = roleMappings.Where(m => m.CompanyId == companyId && m.RoleId == rr.RoleId)
                                                          .Select(m => m.EmployeeId)
                                                          .Distinct().ToList();
                        foreach (var approverId in approversInRole)
                            finalApproverIdsOrdered.Add((approverId, rr.SequenceOrder));
                    }
                }

                var dedup = finalApproverIdsOrdered
                    .Where(t => t.approverId != request.EmployeeId)
                    .GroupBy(t => t.approverId)
                    .Select(g => (approverId: g.Key, sequence: g.Min(x => x.sequence)))
                    .OrderBy(x => x.sequence)
                    .ThenBy(x => x.approverId)
                    .ToList();

                foreach (var (approverId, _) in dedup)
                {
                    await _approvalMasterService.CreateApprovalMaster(new ApprovalMasterRequest
                    {
                        GenericRequestId = genericReq.GenericRequestId,
                        ApproverId = approverId,
                        StatusId = pendingStatusId,
                        Comments = null,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true
                    });
                }

                return new EmployeeLeaveResponse
                {
                    ApplyLeaveId = applyLeaveId,
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    LeaveTypeId = request.LeaveTypeId,
                    LeaveName = request.LeaveName,
                    LeaveCode = request.LeaveCode,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    Reason = request.Reason,
                    Status = pendingStatusId,
                    SubmittedBy = currentUserId,
                    CreatedOn = leaveEntity.CreatedOn,
                    UpdatedOn = leaveEntity.UpdatedOn
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] CreateEmployeeApplyLeave failed");
                throw;
            }
        }



        public async Task<List<EmployeeLeaveResponse>> GetAllEmployeeLeaves()
        {
            try
            {
                var applied = await _employeeLeaveRepository.GetAllEmployeeApplyLeaveAsync();
                return applied?.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] GetAllEmployeeLeaves failed");
                Console.WriteLine("[ERROR] GetAllEmployeeLeaves failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                throw;
            }
        }

        // ----------------- Helpers -----------------

        private EmployeeLeaveResponse MapToResponse(EmployeeLeaveMaster model)
        {
            var approvers = _employeeLeaveRepository.GetApproversByLeaveIdAsync(model.ApplyLeaveId).Result;

            return new EmployeeLeaveResponse
            {
                ApplyLeaveId = model.ApplyLeaveId,
                EmployeeId = model.EmployeeId,
                CompanyId = model.CompanyId,
                LeaveTypeId = model.LeaveTypeId,
                LeaveName = model.LeaveName,
                LeaveCode = model.LeaveCode,
                FromDate = model.FromDate,
                ToDate = model.ToDate,
                Reason = model.Reason,
                Status = model.Status,
                ApprovedBy = approvers.ToList(),
                SubmittedBy = model.SubmittedBy,
                CreatedOn = model.CreatedOn,
                UpdatedOn = model.UpdatedOn
            };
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

        public async Task<List<EmployeeLeaveResponse>> GetLeavesByEmployeeId(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var leaves = await _employeeLeaveRepository.GetEmployeeLeavesByEmployeeIdAsync(employeeId, companyId);
                return leaves?.Select(MapToResponse).ToList() ?? new List<EmployeeLeaveResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetLeavesByEmployeeId failed for EmployeeId: {employeeId}", employeeId);
                throw;
            }
        }
        private async Task<bool> IsLeaveTypeAvailableAsync(int employeeId, int leaveTypeId, int year)
        {
            try
            {
                // Get all allocations for the employee
                var allocations = await _employeeLeaveAllocationService.GetAllocationsByEmployeeAsync(employeeId);

                // Find allocation for requested leave type & year
                var allocation = allocations.FirstOrDefault(a => a.LeaveTypeId == leaveTypeId && a.Year == year);

                if (allocation == null)
                    return false; // Leave type not allocated at all

                return allocation.LeavesRemaining > 0; // True if there are remaining leaves
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking leave availability for EmployeeId: {employeeId}, LeaveTypeId: {leaveTypeId}", employeeId, leaveTypeId);
                throw new InvalidOperationException("Failed to check leave availability. Please try again later.");
            }
        }
        private async Task<int> GetStatusIdAsync(string statusCodeOrName)
        {
            var allStatuses = await _statusMasterService.GetAllStatusByAsync();
            var status = allStatuses.FirstOrDefault(s =>
                string.Equals(s.StatusCode, statusCodeOrName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(s.StatusName, statusCodeOrName, StringComparison.OrdinalIgnoreCase));

            if (status != null)
                return status.StatusId;

            // Status not found → create it
            _logger.LogWarning("Status '{Status}' not found. Creating automatically.", statusCodeOrName);

            var newStatus = await _statusMasterService.CreateStatusAsync(new Common.DTOs.StatusMaster.StatusMasterRequest
            {
                StatusName = statusCodeOrName,
                StatusCode = statusCodeOrName.ToUpper(), // optional: default
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            });

            return newStatus.StatusId;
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
            _logger.LogWarning("RequestType '{TypeName}' not found for company {CompanyId}. Creating automatically.", typeName, companyId);

            var newType = await _requestTypeMasterService.CreateRequestTypeAsync(new RequestTypeMasterRequest
            {
                
                RequestTypeName = typeName,
                RequestTypeCode = typeCodeFallback ?? typeName.ToUpper(),
               
            });

            return newType.RequestTypeId;
        }
    }
}
