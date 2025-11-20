using HIT.Common.DTOs.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ApprovalEngine
{
    public interface IApprovalMasterService
    {
        Task<List<ApprovalMasterFullResponse>> GetAllApprovalMastersByCompany();
        Task<ApprovalMasterResponse> CreateApprovalMaster(ApprovalMasterRequest request);
        Task<List<ApprovalMasterResponse>> GetAllApprovalMasters();
        Task<UpdateApprovalStatusResponse> UpdateApprovalStatusAsync(int approvalId, UpdateApprovalStatusRequest request);
        Task<List<ApprovalMasterWithDetailsResponse>> GetApprovalsByEmployeeIdAsync(int employeeId);
        Task<List<ApprovalMasterResponse>> GetApprovalsByRequestTypeAsync(int requestTypeId);
        Task<List<ApprovalMasterWithDetailsResponse>> GetApprovalsByApproversIDAsync(int approverId);
      Task<List<LeaveRequestWithApprovalResponse>> GetAllLeaveRequestsByEmployeeIdAsync(int approverid);
        Task<List<ExpenseWithApprovalResponse>> GetAllExpenseRequestsByApproverIdAsync(int approverId);
        Task<List<AdvancePaymentRequestWithApprovalResponse>> GetAllAdvancePaymentRequestsByApproverIdAsync(int approverId);
        Task<List<OnDutyWithApprovalResponse>> GetAllOnDutyRequestsByApproverIdAsync(int approverId);




    }
}
