using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.OD;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.StatusMaster;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.DTOs.ApprovalMaster;
using HIT.Common.DTOs.OD;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Interfaces.OD;
using HIT.DAL.Models.ApprovalEngine;
using HIT.DAL.Models.OD;
using HIT.DAL.Repositories.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.OD
{
    public class OnDutyService : IOnDutyService
    {
        private readonly IOnDutyRepository _onDutyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IGenericRequestService _genericRequestService;
        private readonly IApprovalMasterService _approvalMasterService;
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly IApprovalRuleService _approvalRuleService;
        private readonly IApprovalRuleRoleService _approvalRuleRoleService;
        private readonly IRequestTypeMasterService _requestTypeMasterService;
        private readonly IGenericRequestRepository _genericRequestRepository;
        private readonly IRoleService _roleService;
        private readonly IStatusMasterService _statusMasterService;
        private readonly ILogger<OnDutyService> _logger;

        public OnDutyService(
             IOnDutyRepository onDutyRepository,
             IHttpContextAccessor httpContextAccessor,
             ITokenHelper tokenHelper,
             IGenericRequestService genericRequestService,
             IApprovalMasterService approvalMasterService,
             IEmployeeRoleMappingService employeeRoleMappingService,
             IApprovalRuleService approvalRuleService,
             IApprovalRuleRoleService approvalRuleRoleService,
             IRequestTypeMasterService requestTypeMasterService,
             IGenericRequestRepository genericRequestRepository,
             IRoleService roleService,
             IStatusMasterService statusMasterService,
             ILogger<OnDutyService> logger
            )
        {
            _onDutyRepository = onDutyRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _genericRequestService = genericRequestService;
            _approvalMasterService = approvalMasterService;
            _employeeRoleMappingService = employeeRoleMappingService;
            _approvalRuleService = approvalRuleService;
            _approvalRuleRoleService = approvalRuleRoleService;
            _requestTypeMasterService = requestTypeMasterService;
            _genericRequestRepository = genericRequestRepository;
            _roleService = roleService;
            _statusMasterService = statusMasterService;
            _logger = logger;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
            {
                _logger.LogError("GetCurrentCompanyId: Company context missing in token");
                throw new UnauthorizedAccessException("Company context missing");
            }
            _logger.LogInformation("GetCurrentCompanyId: CompanyId={CompanyId}", companyId.Value);
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                _logger.LogError("GetCurrentUserId: User ID not found in token or invalid. UserIdClaim={UserIdClaim}", userIdClaim);
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            }

            _logger.LogInformation("GetCurrentUserId: UserId={UserId}", userId);
            return userId;
        }

        private async Task<int> GetPendingStatusIdAsync(int companyId)
        {
            _logger.LogInformation("GetPendingStatusIdAsync: Starting for CompanyId={CompanyId}", companyId);

            try
            {
                // Try to find existing "Pending" status
                var statuses = await _statusMasterService.GetAllStatusByAsync();
                _logger.LogInformation("GetPendingStatusIdAsync: Retrieved {Count} statuses", statuses?.Count() ?? 0);

                var pendingStatus = statuses.FirstOrDefault(s =>
                    s.StatusName.Equals("Pending", StringComparison.OrdinalIgnoreCase));

                if (pendingStatus != null)
                {
                    _logger.LogInformation("GetPendingStatusIdAsync: Found existing Pending status with StatusId={StatusId}", pendingStatus.StatusId);
                    return pendingStatus.StatusId;
                }

                // If doesn't exist, create it
                _logger.LogWarning("GetPendingStatusIdAsync: Pending status not found. Creating new Pending status.");
                var newStatus = await _statusMasterService.CreateStatusAsync(new Common.DTOs.StatusMaster.StatusMasterRequest
                {
                    StatusName = "Pending",
                    StatusCode = "PENDING",
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                });

                _logger.LogInformation("GetPendingStatusIdAsync: Created new Pending status with StatusId={StatusId}", newStatus.StatusId);
                return newStatus.StatusId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetPendingStatusIdAsync: Failed for CompanyId={CompanyId}", companyId);
                throw;
            }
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

        public async Task<OnDutyResponse> CreateonDutyAsync(OnDutyRequest onDutyRequest)
        {
            _logger.LogInformation("CreateonDutyAsync: Starting OnDuty creation");

            try
            {
                int companyId = GetCurrentCompanyId();
                int currentUserId = GetCurrentUserId();

                var userName = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name ||
                        c.Type == "name" ||
                        c.Type.EndsWith("/name"))?.Value;

                _logger.LogInformation("CreateonDutyAsync: UserName={UserName}, UserId={UserId}, CompanyId={CompanyId}",
                    userName, currentUserId, companyId);

                double? latitude = double.TryParse(
                    _httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == "Latitude")?.Value,
                    out var latVal) ? latVal : null;

                double? longitude = double.TryParse(
                    _httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == "Longitude")?.Value,
                    out var lngVal) ? lngVal : null;

                _logger.LogInformation("CreateonDutyAsync: Latitude={Latitude}, Longitude={Longitude}", latitude, longitude);

                if (string.IsNullOrWhiteSpace(userName))
                {
                    _logger.LogError("CreateonDutyAsync: CreatedBy (userName) is missing");
                    throw new ArgumentException("CreatedBy is required.");
                }

                // Get pending status
                int pendingStatusId = await GetPendingStatusIdAsync(companyId);
                _logger.LogInformation("CreateonDutyAsync: Using PendingStatusId={StatusId}", pendingStatusId);

                // 1️⃣ Save OnDuty Entry
                _logger.LogInformation("CreateonDutyAsync: Creating OnDuty entity");
                var onDutyEntity = new OnDuty
                {
                    InDateTime = onDutyRequest.InDateTime,
                    OutDateTime = onDutyRequest.OutDateTime,
                    Longitude = longitude,
                    Latitude = latitude,
                    Reason = onDutyRequest.Reason,
                    StatusId = pendingStatusId,
                    IsActive = onDutyRequest.IsActive,
                    AppliedBy = userName,
                    AppliedAt = DateTime.UtcNow,
                    CompanyId = companyId,
                    AppliedByInt = currentUserId
                };

                int onDutyId = await _onDutyRepository.CreateOnDutyAsync(onDutyEntity);
                _logger.LogInformation("CreateonDutyAsync: OnDuty created with OnDutyId={OnDutyId}", onDutyId);

                // 2️⃣ Resolve Request Type ID
                _logger.LogInformation("CreateonDutyAsync: Resolving RequestType");
                int requestTypeId = await ResolveRequestTypeIdAsync(companyId, "onDuty", "OD");
                _logger.LogInformation("CreateonDutyAsync: RequestTypeId={RequestTypeId}", requestTypeId);

                // 3️⃣ Create Generic Request
                _logger.LogInformation("CreateonDutyAsync: Creating GenericRequest");
                var genericReq = await _genericRequestService.CreateGenericRequestAsync(
                    new GenericRequestMasterRequest
                    {
                        RequestTypeId = requestTypeId,
                        StatusId = pendingStatusId,
                        CreatedOn = DateTime.UtcNow,
                        ReferenceId= onDutyId,
                        IsActive = true
                    });
                _logger.LogInformation("CreateonDutyAsync: GenericRequest created with GenericRequestId={GenericRequestId}",
                    genericReq.GenericRequestId);

                // 4️⃣ Find Approval Rule
                _logger.LogInformation("CreateonDutyAsync: Finding approval rule for 'onDuty'");
                var rules = await _approvalRuleService.GetAllAprovalRuleAsync();
                var approvalRule = rules.FirstOrDefault(r =>
                    r.CompanyId == companyId &&
                    r.RequestType.Equals("onDuty", StringComparison.OrdinalIgnoreCase));

                if (approvalRule == null)
                {
                    _logger.LogWarning("CreateonDutyAsync: Approval rule not found. Creating new rule.");
                    approvalRule = await _approvalRuleService.CreateApprovalRuleAsync(
                        new ApprovalRuleRequest
                        {
                            RequestType = "onDuty",
                            AllowCustomApprover = true
                        });

                    _logger.LogInformation("CreateonDutyAsync: Created approval rule with RuleId={RuleId}", approvalRule.RuleId);

                    // Auto-create default role mappings
                    var allRoles = await _roleService.GetAllRolesAsync();
                    var defaultRoles = allRoles.Where(r => r.RoleName == "Manager" || r.RoleName == "HR").ToList();
                    _logger.LogInformation("CreateonDutyAsync: Found {Count} default roles (Manager/HR)", defaultRoles.Count);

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
                        _logger.LogInformation("CreateonDutyAsync: Mapped RoleId={RoleId} to RuleId={RuleId} with Sequence={Sequence}",
                            role.RoleID, approvalRule.RuleId, seq - 1);
                    }
                }
                else
                {
                    _logger.LogInformation("CreateonDutyAsync: Found existing approval rule with RuleId={RuleId}", approvalRule.RuleId);
                }

                // 5️⃣ Fetch rule-role mappings
                _logger.LogInformation("CreateonDutyAsync: Fetching rule-role mappings");
                var ruleRoles = await _approvalRuleRoleService.GetAllAprovalRuleAsync();
                var approverRoles = ruleRoles
                    .Where(rr => rr.RuleId == approvalRule.RuleId)
                    .OrderBy(rr => rr.SequenceOrder)
                    .ToList();

                _logger.LogInformation("CreateonDutyAsync: Found {Count} approver roles", approverRoles.Count);

                if (!approverRoles.Any())
                {
                    _logger.LogError("CreateonDutyAsync: No approval roles configured for 'onDuty'");
                    throw new InvalidOperationException("Approval roles not configured for 'onDuty'.");
                }

                // 6️⃣ Map Roles → Employees
                // 6️⃣ Determine Approvers (Custom or Role-based)
                _logger.LogInformation("CreateonDutyAsync: Determining approvers...");

                var finalApprovers = new List<(int approverId, int sequence)>();

                if (onDutyRequest.CustomApproverIds != null && onDutyRequest.CustomApproverIds.Any())
                {
                    _logger.LogInformation("CreateonDutyAsync: Using CustomApproverIds provided by user | Count={Count}",
                        onDutyRequest.CustomApproverIds.Count);

                    int seq = 1;
                    foreach (var approverId in onDutyRequest.CustomApproverIds.Distinct())
                    {
                        finalApprovers.Add((approverId, seq++));
                        _logger.LogDebug("CreateonDutyAsync: Added custom approver ApproverId={ApproverId}, Sequence={Sequence}",
                            approverId, seq - 1);
                    }
                }
                else
                {
                    _logger.LogInformation("CreateonDutyAsync: No CustomApproverIds provided. Falling back to role-based mapping.");

                    foreach (var rr in approverRoles)
                    {
                        var employees = await _employeeRoleMappingService.GetEmployeesByRoleAsync(rr.RoleId, companyId);
                        _logger.LogInformation("CreateonDutyAsync: RoleId={RoleId} has {Count} employees", rr.RoleId, employees.Count());

                        foreach (var emp in employees)
                        {
                            finalApprovers.Add((emp.EmployeeId, rr.SequenceOrder));
                            _logger.LogDebug("CreateonDutyAsync: Added approver EmployeeId={EmployeeId}, Sequence={Sequence}",
                                emp.EmployeeId, rr.SequenceOrder);
                        }
                    }
                }

                _logger.LogInformation("CreateonDutyAsync: Final approver count = {Count}", finalApprovers.Count);


                _logger.LogInformation("CreateonDutyAsync: Total approvers: {Count}", finalApprovers.Count);

                // 7️⃣ Create Approval Master Records
                _logger.LogInformation("CreateonDutyAsync: Creating ApprovalMaster records");
                foreach (var approver in finalApprovers)
                {
                    await _approvalMasterService.CreateApprovalMaster(new ApprovalMasterRequest
                    {
                        GenericRequestId = genericReq.GenericRequestId,
                        ApproverId = approver.approverId,
                        StatusId = pendingStatusId,
                        Comments = null,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true
                    });
                    _logger.LogDebug("CreateonDutyAsync: Created ApprovalMaster for ApproverId={ApproverId}", approver.approverId);
                }

                // 8️⃣ Return response
                _logger.LogInformation("CreateonDutyAsync: OnDuty creation completed successfully. OnDutyId={OnDutyId}", onDutyId);

                return new OnDutyResponse
                {
                    OnDutyID = onDutyId,
                    RequestTypeId = requestTypeId,
                    GenericRequestId = genericReq.GenericRequestId,
                    Approvers = finalApprovers.Select(fa => fa.approverId).ToList(),
                    StatusId = pendingStatusId,
                    Message = "OnDuty created and approval workflow started.",
                    AppliedBy = userName,
                    AppliedAt = DateTime.UtcNow,
                    InDateTime = onDutyEntity.InDateTime,
                    OutDateTime = onDutyEntity.OutDateTime,
                    Latitude = onDutyEntity.Latitude,
                    Longitude = onDutyEntity.Longitude,
                    Reason = onDutyEntity.Reason,
                    IsActive = true,
                    CompanyId = companyId,
                    AppliedByInt = currentUserId,
                    CustomApproverIds=onDutyEntity.CustomApproverIds
                    
                    
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateonDutyAsync: Failed with exception");
                throw;
            }
        }

        public async Task<OnDutyResponse?> GetOnDutyByIdAsync(int onDutyId)
        {
            _logger.LogInformation("GetOnDutyByIdAsync: Fetching OnDuty with OnDutyId={OnDutyId}", onDutyId);

            try
            {
                int companyId = GetCurrentCompanyId();
                var onDuty = await _onDutyRepository.GetonDutyById(onDutyId, companyId);

                if (onDuty == null)
                {
                    _logger.LogWarning("GetOnDutyByIdAsync: OnDuty not found for OnDutyId={OnDutyId}", onDutyId);
                    return null;
                }

                _logger.LogInformation("GetOnDutyByIdAsync: Successfully retrieved OnDuty");

                return new OnDutyResponse
                {
                    OnDutyID = onDuty.OnDutyID,
                    InDateTime = onDuty.InDateTime,
                    OutDateTime = onDuty.OutDateTime,
                    Latitude = onDuty.Latitude,
                    Longitude = onDuty.Longitude,
                    Reason = onDuty.Reason,
                    IsActive = onDuty.IsActive,
                    StatusId = onDuty.StatusId,
                    AppliedBy = onDuty.AppliedBy,
                    AppliedAt = onDuty.AppliedAt,
                    AppliedByInt = onDuty.AppliedByInt,
                    RequestTypeId = 0,
                    GenericRequestId = 0,
                    Approvers = new List<int>(),
                    Message = string.Empty,
                    CustomApproverIds= onDuty.CustomApproverIds,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetOnDutyByIdAsync: Failed for OnDutyId={OnDutyId}", onDutyId);
                throw;
            }
        }

        public async Task<List<OnDutyResponse>> GetAllOnDutyAsync()
        {
            _logger.LogInformation("GetAllOnDutyAsync: Fetching all OnDuty records");

            try
            {
                int companyId = GetCurrentCompanyId();
                var onDutyList = (await _onDutyRepository.GetAllOnDutyAsync(companyId)) ?? new List<OnDuty>();

                _logger.LogInformation("GetAllOnDutyAsync: Retrieved {Count} OnDuty records", onDutyList.Count);

                var responseList = new List<OnDutyResponse>();

                foreach (var od in onDutyList)
                {
                    var approvers = await _onDutyRepository.GetApproversByOnDutyIdAsync(od.OnDutyID);
                    _logger.LogDebug("GetAllOnDutyAsync: OnDutyId={OnDutyId} has {Count} approvers", od.OnDutyID, approvers.Count());

                    responseList.Add(new OnDutyResponse
                    {
                        OnDutyID = od.OnDutyID,
                        InDateTime = od.InDateTime,
                        OutDateTime = od.OutDateTime,
                        Latitude = od.Latitude,
                        Longitude = od.Longitude,
                        Reason = od.Reason,
                        IsActive = od.IsActive,
                        StatusId = od.StatusId,
                        AppliedBy = od.AppliedBy ?? string.Empty,
                        AppliedAt = od.AppliedAt,
                        CompanyId = od.CompanyId,
                        AppliedByInt = od.AppliedByInt,
                        CustomApproverIds= od.CustomApproverIds,
                        RequestTypeId = 0,
                        GenericRequestId = 0,
                        Approvers = approvers.Distinct().ToList(),
                        Message = string.Empty
                    });
                }

                _logger.LogInformation("GetAllOnDutyAsync: Successfully processed all records");
                return responseList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllOnDutyAsync: Failed");
                throw;
            }
        }
    }
}
