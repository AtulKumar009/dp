using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.AdvancePay;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Interfaces.Expenses;
using HIT.DAL.Interfaces.OD;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalEngine
{
    public class GenericRequestStatusSyncService : IGenericRequestStatusSyncService
    {
        private readonly ILogger<GenericRequestStatusSyncService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IRequestTypeRepository _requestTypeRepository;
        private readonly IGenericRequestRepository _genericRequestRepository;
        private readonly IEmployeeLeaveRepository _employeeLeaveRepository;
        private readonly IOnDutyRepository _onDutyRepository;
        private readonly IAdvancePaymentRepository _advancePaymentRepository;  // ✅ Add this
        private readonly IExpenseDetailsRepository _expenseDetailsRepository;

        public GenericRequestStatusSyncService(
            ILogger<GenericRequestStatusSyncService> logger,
            IRequestTypeRepository requestTypeRepository,
            IExpenseDetailsRepository expenseDetailsRepository,
              IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IGenericRequestRepository genericRequestRepository,
            IEmployeeLeaveRepository employeeLeaveRepository,
            IOnDutyRepository onDutyRepository,
            IAdvancePaymentRepository advancePaymentRepository)  // ✅ Add this parameter
        {
            _logger = logger;
            _requestTypeRepository = requestTypeRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _genericRequestRepository = genericRequestRepository;
            _employeeLeaveRepository = employeeLeaveRepository;
            _onDutyRepository = onDutyRepository;
            _advancePaymentRepository = advancePaymentRepository;  // ✅ Add this
            _expenseDetailsRepository = expenseDetailsRepository;
        }

        public async Task SyncStatusAsync(int genericRequestId, int statusId, int requestTypeId)
        {
            try
            {
                _logger.LogInformation($"SyncStatusAsync: Starting sync for GenericRequestId={genericRequestId}, RequestTypeId={requestTypeId}");

                // ========== 1. Update GenericRequestMaster Status ==========
                await _genericRequestRepository.UpdateStatusAsync(genericRequestId, statusId);
                _logger.LogInformation($"✅ Updated GenericRequestMaster.StatusId = {statusId}");

                // ========== 2. Get RequestType to determine which module to sync ==========
                var requestType = await _requestTypeRepository.GetByIdAsync(requestTypeId);
                if (requestType == null)
                {
                    _logger.LogWarning($"⚠️ RequestTypeId={requestTypeId} not found in RequestTypeMaster");
                    return;
                }

                _logger.LogInformation($"Found RequestType: Code={requestType.RequestTypeCode}, Name={requestType.RequestTypeName}");

                // ========== 3. Get ReferenceId from GenericRequest ==========
                var genericRequest = await _genericRequestRepository.GetByIdAsync(genericRequestId);
                if (genericRequest == null || !genericRequest.ReferenceId.HasValue)
                {
                    _logger.LogWarning($"⚠️ GenericRequestId={genericRequestId} has no ReferenceId - cannot sync to module");
                    return;
                }

                int referenceId = genericRequest.ReferenceId.Value;
                _logger.LogInformation($"ReferenceId found: {referenceId}");

                // ========== 4. Route to correct module based on RequestTypeName ==========
                switch (requestType.RequestTypeName?.Trim().ToUpperInvariant())
                {
                    case "LEAVE":
                        await SyncLeaveStatusAsync(referenceId, statusId);
                        break;

                    case "ADVANCE PAYMENT":
                    case "ADVANCEPAYMENT":
                        await SyncAdvancePaymentStatusAsync(referenceId, statusId);
                        break;

                    case "ONDUTY":
                        await SyncOnDutyStatusAsync(referenceId, statusId);
                        break;

                    case "EXPENSE":
                        await SyncExpenseStatusAsync(referenceId, statusId);
                        break;

                    default:
                        _logger.LogWarning($"⚠️ Unknown RequestTypeName: {requestType.RequestTypeName}");
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ SyncStatusAsync failed for GenericRequestId={genericRequestId}");
                throw;
            }
        }

        private async Task SyncLeaveStatusAsync(int leaveId, int statusId)
        {
            try
            {
                _logger.LogInformation($"Syncing to EmployeeLeave: LeaveId={leaveId}, StatusId={statusId}");
                await _employeeLeaveRepository.UpdateLeaveStatusAsync(leaveId, statusId);
                _logger.LogInformation($"✅ EmployeeLeave updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to sync EmployeeLeave for LeaveId={leaveId}");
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
        private async Task SyncExpenseStatusAsync(int expenseId, int statusId)
        {
            try
            {
                _logger.LogInformation($"Syncing to Expense: ExpenseId={expenseId}, StatusId={statusId}");

                int companyId = GetCurrentCompanyId(); // You need to get this from context

                await _expenseDetailsRepository.UpdateExpenseStatusAsync(expenseId, statusId, companyId);

                _logger.LogInformation($"✅ Expense updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to sync Expense for ExpenseId={expenseId}");
                throw;
            }
        }

        // ✅ IMPLEMENT THIS METHOD
        private async Task SyncAdvancePaymentStatusAsync(int advanceId, int statusId)
        {
            try
            {
                _logger.LogInformation($"Syncing to AdvancePayment: AdvancePaymentId={advanceId}, StatusId={statusId}");
                await _advancePaymentRepository.UpdateAdvancePaymentStatusAsync(advanceId, statusId);
                _logger.LogInformation($"✅ AdvancePayment updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to sync AdvancePayment for AdvancePaymentId={advanceId}");
                throw;
            }
        }

        private async Task SyncOnDutyStatusAsync(int onDutyId, int statusId)
        {
            try
            {
                _logger.LogInformation($"Syncing to OnDuty: OnDutyId={onDutyId}, StatusId={statusId}");
                await _onDutyRepository.UpdateOnDutyStatusAsync(onDutyId, statusId);
                _logger.LogInformation($"✅ OnDuty updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to sync OnDuty for OnDutyId={onDutyId}");
                throw;
            }
        }

      
    }
}
