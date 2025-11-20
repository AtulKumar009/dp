using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApprovalEngine
{
    public interface IApprovalMasterRepository
    {
        Task<int> CreateApprovalMasterAsync(ApprovalMasterModel approvalMaster);
        Task<IEnumerable<ApprovalMasterModel>> GetAllApprovalMastersAsync();
        Task<IEnumerable<ApprovalMasterModel>> GetApproversByGenericRequestIdsAsync(IEnumerable<int> genericRequestIds);
        Task<Dictionary<int, List<int>>> GetApproversByOnDutyIdsAsync(IEnumerable<int> onDutyIds);
        Task<ApprovalMasterModel?> GetApprovalMasterByIdAsync(int approvalId, int companyId);
        Task UpdateApprovalMasterAsync(ApprovalMasterModel model);
        Task<List<ApprovalMasterWithDetailsModel>> GetApprovalsByEmployeeIdAsync(int employeeId, int companyId);

        Task<List<ApprovalMasterModel>> GetApprovalsByRequestTypeAsync(int requestTypeId, int companyId);

        Task<IEnumerable<ApprovalMasterModel>> GetAllApprovalMastersByCompanyAsync(int companyId);


        Task<List<ApprovalMasterModel>> GetApprovalsByGenericRequestIdAsync(int genericRequestId, int companyId);

        Task<List<ApprovalMasterWithDetailsModel>> GetApprovalsByApproversIDAsync(int employeeId, int companyId);
        Task<List<LeaveRequestWithApprovalModel>> GetAllLeaveRequestsByApproverIdForLeaveAsync(int approverId, int companyId);
        Task<List<LeaveRequestWithApprovalModel>> GetAllRequestsByApproverIdAndTypeAsync(int approverId, int companyId, string requestTypeName);
        Task<List<ExpenseRequestWithApprovalModel>> GetAllExpenseRequestsByApproverIdAsync(int approverId, int companyId);
        Task<List<AdvancePaymentRequestWithApprovalModel>> GetAllAdvancePaymentRequestsByApproverIdAsync(int approverId, int companyId);
        Task<List<OnDutyRequestWithApprovalModel>> GetAllOnDutyRequestsByApproverIdAsync(int approverId, int companyId);






    }
}
