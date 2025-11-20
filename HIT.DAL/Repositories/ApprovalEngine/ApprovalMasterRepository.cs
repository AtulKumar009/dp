using Dapper;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class ApprovalMasterRepository : BaseRepository, IApprovalMasterRepository
    {

        private readonly ILogger<ApprovalMasterRepository> _logger;

        public ApprovalMasterRepository(ILogger<ApprovalMasterRepository> logger)
        {
            _logger = logger;
        }

        public async Task<int> CreateApprovalMasterAsync(ApprovalMasterModel approvalMaster)
        {
          

            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@GenericRequestId", approvalMaster.GenericRequestId);
                parameters.Add("@ApproverId", approvalMaster.ApproverId);
                parameters.Add("@StatusId", approvalMaster.StatusId);
                parameters.Add("@CompanyId", approvalMaster.CompanyId);
                parameters.Add("Comments", approvalMaster.Comments);
                parameters.Add("CreatedOn", approvalMaster.CreatedOn);
                parameters.Add("UpdatedOn", approvalMaster.UpdatedOn);
                parameters.Add("IsActive", approvalMaster.IsActive);

                string sql = @"
                INSERT INTO ApprovalMaster 
                (GenericRequestId, ApproverId, StatusId, CompanyId, Comments, CreatedOn, UpdatedOn, IsActive)
                VALUES 
                (@GenericRequestId, @ApproverId, @StatusId, @CompanyId, @Comments, @CreatedOn, @UpdatedOn, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, parameters);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
       
        public async Task<IEnumerable<ApprovalMasterModel>> GetApproversByGenericRequestIdsAsync(IEnumerable<int> genericRequestIds)
        {
            if (genericRequestIds == null || !genericRequestIds.Any())
                return new List<ApprovalMasterModel>();

            using var connection = CreateConnection();
            string sql = @"
        SELECT * 
        FROM ApprovalMaster 
        WHERE GenericRequestId IN @GenericRequestIds";

            return await connection.QueryAsync<ApprovalMasterModel>(sql, new { GenericRequestIds = genericRequestIds });
        }
        public async Task<ApprovalMasterModel?> GetApprovalMasterByIdAsync(int approvalId, int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = @"
            SELECT * 
            FROM ApprovalMaster 
            WHERE ApprovalId = @ApprovalId 
              AND CompanyId = @CompanyId 
              AND IsActive = 1";

                return await connection.QueryFirstOrDefaultAsync<ApprovalMasterModel>(sql, new { ApprovalId = approvalId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalMasterByIdAsync: {ex.Message}");
                throw;
            }
        }
        public async Task UpdateApprovalMasterAsync(ApprovalMasterModel model)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = @"
            UPDATE ApprovalMaster 
            SET StatusId = @StatusId,
                Comments = @Comments,
                UpdatedOn = @UpdatedOn
            WHERE ApprovalId = @ApprovalId 
              AND CompanyId = @CompanyId";

                await connection.ExecuteAsync(sql, new
                {
                    StatusId = model.StatusId,
                    Comments = model.Comments,
                    UpdatedOn = model.UpdatedOn,
                    ApprovalId = model.ApprovalId,
                    CompanyId = model.CompanyId
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateApprovalMasterAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<ApprovalMasterModel>> GetAllApprovalMastersAsync()
        {
            
            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM ApprovalMaster ";
                return await connection.QueryAsync<ApprovalMasterModel>(sql);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<ApprovalMasterModel>> GetAllApprovalMastersByCompanyAsync(int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = @"
            SELECT 
                ApprovalId,
                GenericRequestId,
                ApproverId,
                StatusId,
                CompanyId,
                Comments,
                CreatedOn,
                UpdatedOn,
                IsActive
            FROM ApprovalMaster
            WHERE CompanyId = @CompanyId";

                return await connection.QueryAsync<ApprovalMasterModel>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DAL ERROR] {ex.Message}");
                throw;
            }
        }

        public async Task<List<ApprovalMasterWithDetailsModel>> GetApprovalsByApproversIDAsync(int approverId, int companyId)
        {
            try
            {
                using var connection = CreateConnection();

                string sql = @"
SELECT 
    am.ApprovalId,
    am.GenericRequestId,
    am.ApproverId,
    am.StatusId,
    am.Comments,
    am.CreatedOn,
    am.UpdatedOn,
    am.IsActive,
    am.CompanyId,

    gr.RequestTypeId,
    gr.EmployeeId AS RequestedByEmployeeId,

    rt.RequestTypeName,
    rt.RequestTypeCode,

    eal.FromDate,
    eal.ToDate,
    eal.Reason,

    -- Approver Name (can come from Users or Employees)
    ISNULL(u.Name, emp.FullName) AS ApproverName,
    ISNULL(u.EmailOrPhone, emp.WorkEmail) AS ApproverEmail

FROM ApprovalMaster am
INNER JOIN GenericRequestMaster gr ON gr.GenericRequestId = am.GenericRequestId
INNER JOIN RequestTypeMaster rt ON rt.RequestTypeId = gr.RequestTypeId
LEFT JOIN EmployeeApplyLeaves eal ON eal.ApplyLeaveId = gr.ReferenceId
LEFT JOIN Users u ON u.UserId = am.ApproverId AND u.CompanyId = am.CompanyId
LEFT JOIN Employees emp ON emp.Id = am.ApproverId AND emp.CompanyId = am.CompanyId

WHERE am.ApproverId = @ApproverId
  AND am.CompanyId = @CompanyId
  AND am.IsActive = 1

ORDER BY am.CreatedOn DESC;";

                var result = await connection.QueryAsync<ApprovalMasterWithDetailsModel>(
                    sql,
                    new { ApproverId = approverId, CompanyId = companyId }
                );

                if (!result.Any())
                {
                    Console.WriteLine($"[INFO] No approvals found for ApproverId={approverId}, CompanyId={companyId}");
                    return new List<ApprovalMasterWithDetailsModel>();
                }

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalsByApproversIDAsync failed: {ex.Message}");
                throw new Exception("Failed to fetch approvals for the specified approver. Please try again later.", ex);
            }
        }
        public async Task<List<LeaveRequestWithApprovalModel>> GetAllLeaveRequestsByApproverIdForLeaveAsync(int approverId, int companyId)
        {
            try
            {
                using var connection = CreateConnection();

                string sql = @"
SELECT 
    gr.GenericRequestId,
    gr.RequestTypeId,
    gr.EmployeeId,
    gr.CompanyId,
    gr.StatusId,
    gr.CreatedOn,
    gr.UpdatedOn,
    eal.ApplyLeaveId,
    eal.LeaveName,
    eal.LeaveCode,
    eal.FromDate,
    eal.ToDate,
    eal.Reason,
    am.ApprovalId,
    am.ApproverId,
    am.StatusId AS ApprovalStatusId,
    am.Comments,
    am.CreatedOn AS ApprovalCreatedOn,
    am.UpdatedOn AS ApprovalUpdatedOn,
    rt.RequestTypeName,
    rt.RequestTypeCode,
    emp.FullName AS EmployeeName,
    emp.WorkEmail,
    COALESCE(ea.FullName, ua.Name) AS ApproverName,
    COALESCE(ea.WorkEmail, ua.EmailOrPhone) AS ApproverEmail
FROM ApprovalMaster am
INNER JOIN GenericRequestMaster gr ON am.GenericRequestId = gr.GenericRequestId
LEFT JOIN EmployeeApplyLeaves eal ON eal.ApplyLeaveId = gr.ReferenceId
LEFT JOIN RequestTypeMaster rt ON rt.RequestTypeId = gr.RequestTypeId
LEFT JOIN Employees emp ON emp.Id = gr.EmployeeId
OUTER APPLY (
    SELECT e.FullName, e.WorkEmail
    FROM Employees e
    WHERE e.Id = am.ApproverId
) ea
OUTER APPLY (
    SELECT u.Name, u.EmailOrPhone
    FROM Users u
    WHERE u.UserId = am.ApproverId
) ua
WHERE am.ApproverId = @ApproverId
  AND gr.CompanyId = @CompanyId
  AND gr.IsActive = 1
  AND rt.RequestTypeName = 'Leave' 
ORDER BY am.CreatedOn DESC;";

                var result = await connection.QueryAsync<LeaveRequestWithApprovalModel>(
                    sql, new { ApproverId = approverId, CompanyId = companyId });

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllLeaveRequestsByApproverIdForLeaveAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<List<AdvancePaymentRequestWithApprovalModel>> GetAllAdvancePaymentRequestsByApproverIdAsync(int approverId, int companyId)
        {
            try
            {
                using var connection = CreateConnection();

                _logger.LogInformation("[INFO] Starting GetAllAdvancePaymentRequestsByApproverIdAsync | ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);

                string sql = @"
SELECT 
    gr.GenericRequestId,
    gr.RequestTypeId,
    gr.EmployeeId,
    gr.CompanyId,
    gr.StatusId,
    gr.CreatedOn,
    gr.UpdatedOn,
    ap.AdvancePaymentId,
    ap.AdvancePaymentAmount,
    ap.AdvancePaymentType,
    ap.NoOfInstallments,
    ap.InstallmentAmount,
    ap.RepaymentStartDate,
    ap.RepaymentEndDate,
    ap.AmountRepaid,
    ap.BalanceAmount,
    ap.IsFullyRepaid,
    ap.RepaymentMode,
    ap.Reason,
    am.ApprovalId,
    am.ApproverId,
    am.StatusId AS ApprovalStatusId,
    am.Comments,
    am.CreatedOn AS ApprovalCreatedOn,
    am.UpdatedOn AS ApprovalUpdatedOn,
    rt.RequestTypeName,
    rt.RequestTypeCode,
    emp.FullName AS EmployeeName,
    emp.WorkEmail,
    COALESCE(ea.FullName, ua.Name) AS ApproverName,
    COALESCE(ea.WorkEmail, ua.EmailOrPhone) AS ApproverEmail
FROM ApprovalMaster am
INNER JOIN GenericRequestMaster gr ON am.GenericRequestId = gr.GenericRequestId
LEFT JOIN AdvancePayment ap ON ap.AdvancePaymentId = gr.ReferenceId
LEFT JOIN RequestTypeMaster rt ON rt.RequestTypeId = gr.RequestTypeId
LEFT JOIN Employees emp ON emp.Id = gr.EmployeeId
OUTER APPLY (
    SELECT e.FullName, e.WorkEmail
    FROM Employees e
    WHERE e.Id = am.ApproverId
) ea
OUTER APPLY (
    SELECT u.Name, u.EmailOrPhone
    FROM Users u
    WHERE u.UserId = am.ApproverId
) ua
WHERE am.ApproverId = @ApproverId
  AND gr.CompanyId = @CompanyId
  AND gr.IsActive = 1
  AND REPLACE(LOWER(rt.RequestTypeName), ' ', '') = 'advancepayment'
ORDER BY am.CreatedOn DESC;";

                _logger.LogDebug("[DEBUG] Executing SQL:\n{Sql}\nParams => ApproverId={ApproverId}, CompanyId={CompanyId}", sql, approverId, companyId);

                var startTime = DateTime.Now;
                var result = await connection.QueryAsync<AdvancePaymentRequestWithApprovalModel>(sql, new { ApproverId = approverId, CompanyId = companyId });
                var duration = DateTime.Now - startTime;

                var list = result.ToList();
                _logger.LogDebug("[DEBUG] SQL executed successfully in {ElapsedMs} ms | Records returned: {Count}", duration.TotalMilliseconds, list.Count);

                if (list.Count == 0)
                {
                    _logger.LogWarning("[WARN] No Advance Payment records found for ApproverId={ApproverId}, CompanyId={CompanyId}. Possible causes: no match, inactive request, or request type mismatch.", approverId, companyId);
                }
                else
                {
                    int index = 1;
                    foreach (var item in list)
                    {
                        _logger.LogInformation("[INFO] Record #{Index} => RequestId={RequestId}, Employee={EmployeeName}, Status={StatusId}, Amount={AdvancePaymentAmount}, Type={AdvancePaymentType}, Approver={ApproverName}",
                            index++, item.GenericRequestId, item.EmployeeName, item.StatusId, item.AdvancePaymentAmount, item.AdvancePaymentType, item.ApproverName);
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Exception in GetAllAdvancePaymentRequestsByApproverIdAsync | ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);
                throw;
            }
        }


        public async Task<List<LeaveRequestWithApprovalModel>> GetAllRequestsByApproverIdAndTypeAsync(int approverId, int companyId, string requestTypeName)
        {
            try
            {
                using var connection = CreateConnection();

                string sql = @"
SELECT 
    gr.GenericRequestId,
    gr.RequestTypeId,
    gr.EmployeeId,
    gr.CompanyId,
    gr.StatusId,
    gr.CreatedOn,
    gr.UpdatedOn,
    eal.ApplyLeaveId,
    eal.LeaveName,
    eal.LeaveCode,
    eal.FromDate,
    eal.ToDate,
    eal.Reason,
    am.ApprovalId,
    am.ApproverId,
    am.StatusId AS ApprovalStatusId,
    am.Comments,
    am.CreatedOn AS ApprovalCreatedOn,
    am.UpdatedOn AS ApprovalUpdatedOn,
    rt.RequestTypeName,
    rt.RequestTypeCode,
    emp.FullName AS EmployeeName,
    emp.WorkEmail,
    COALESCE(ea.FullName, ua.Name) AS ApproverName,
    COALESCE(ea.WorkEmail, ua.EmailOrPhone) AS ApproverEmail
FROM ApprovalMaster am
INNER JOIN GenericRequestMaster gr ON am.GenericRequestId = gr.GenericRequestId
LEFT JOIN EmployeeApplyLeaves eal ON eal.ApplyLeaveId = gr.ReferenceId
LEFT JOIN RequestTypeMaster rt ON rt.RequestTypeId = gr.RequestTypeId
LEFT JOIN Employees emp ON emp.Id = gr.EmployeeId
OUTER APPLY (
    SELECT e.FullName, e.WorkEmail
    FROM Employees e
    WHERE e.Id = am.ApproverId
) ea
OUTER APPLY (
    SELECT u.Name, u.EmailOrPhone
    FROM Users u
    WHERE u.UserId = am.ApproverId
) ua
WHERE am.ApproverId = @ApproverId
  AND gr.CompanyId = @CompanyId
  AND gr.IsActive = 1
  AND rt.RequestTypeName = @RequestTypeName
ORDER BY am.CreatedOn DESC;";

                var result = await connection.QueryAsync<LeaveRequestWithApprovalModel>(
                    sql, new { ApproverId = approverId, CompanyId = companyId, RequestTypeName = requestTypeName });

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllRequestsByApproverIdAndTypeAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<List<ExpenseRequestWithApprovalModel>> GetAllExpenseRequestsByApproverIdAsync(int approverId, int companyId)
        {
            _logger.LogInformation("[INFO] Starting GetAllExpenseRequestsByApproverIdAsync | ApproverId={ApproverId}, CompanyId={CompanyId}",
                approverId, companyId);

            try
            {
                using var connection = CreateConnection();

                const string sql = @"
SELECT 
    gr.GenericRequestId,
    gr.RequestTypeId,
    gr.EmployeeId,
    gr.CompanyId,
    gr.StatusId,
    gr.CreatedOn,
    gr.UpdatedOn,
    ed.ExpenseDetailsId,
    ed.HeaderId,
    ed.ExpenseDetailsName,
    ed.ExpenseDate,
    ed.ExpenseLastDate,
    ed.Amount,
    ed.Description,
    ed.FileName,
    ed.FilePath,
    ed.FileType,
    ed.StatusId AS ExpenseStatusId,
    am.ApprovalId,
    am.ApproverId AS MasterApproverId,
    am.StatusId AS ApprovalStatusId,
    am.Comments,
    am.CreatedOn AS ApprovalCreatedOn,
    am.UpdatedOn AS ApprovalUpdatedOn,
    rt.RequestTypeName,
    rt.RequestTypeCode,
    emp.FullName AS EmployeeName,
    emp.WorkEmail,
    ca.ApproverId AS CustomApproverId,
    COALESCE(ea.FullName, ua.Name) AS ApproverName,
    COALESCE(ea.WorkEmail, ua.EmailOrPhone) AS ApproverEmail
FROM GenericRequestMaster gr
LEFT JOIN ExpenseDetails ed ON ed.ExpenseDetailsId = gr.ReferenceId
LEFT JOIN ExpenseCustomApprovers ca ON ca.ExpenseDetailsId = ed.ExpenseDetailsId
LEFT JOIN ApprovalMaster am ON am.GenericRequestId = gr.GenericRequestId
LEFT JOIN RequestTypeMaster rt ON rt.RequestTypeId = gr.RequestTypeId
LEFT JOIN Employees emp ON emp.Id = gr.EmployeeId
OUTER APPLY (
    SELECT e.FullName, e.WorkEmail
    FROM Employees e
    WHERE e.Id = ca.ApproverId
) ea
OUTER APPLY (
    SELECT u.Name, u.EmailOrPhone
    FROM Users u
    WHERE u.UserId = ca.ApproverId
) ua
WHERE ca.ApproverId = @ApproverId
  AND gr.CompanyId = @CompanyId
  AND gr.IsActive = 1
  AND rt.RequestTypeName = 'Expense'
ORDER BY gr.CreatedOn DESC;";

                _logger.LogDebug("[DEBUG] Executing Expense approver query | ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);

                var result = await connection.QueryAsync<ExpenseRequestWithApprovalModel>(sql, new
                {
                    ApproverId = approverId,
                    CompanyId = companyId
                });

                int count = result?.Count() ?? 0;

                if (count == 0)
                {
                    _logger.LogWarning("[WARN] No Expense records found | ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);
                }
                else
                {
                    _logger.LogInformation("[INFO] Retrieved {Count} Expense records | ApproverId={ApproverId}, CompanyId={CompanyId}", count, approverId, companyId);
                }

                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Exception in GetAllExpenseRequestsByApproverIdAsync | ApproverId={ApproverId}, CompanyId={CompanyId}",
                    approverId, companyId);
                throw;
            }
        }

        public async Task<List<OnDutyRequestWithApprovalModel>> GetAllOnDutyRequestsByApproverIdAsync(int approverId, int companyId)
        {
            _logger.LogInformation("[INFO] Starting GetAllOnDutyRequestsByApproverIdAsync | ApproverId={ApproverId}, CompanyId={CompanyId}",
                approverId, companyId);

            try
            {
                using var connection = CreateConnection();

                const string sql = @"
SELECT 
    gr.GenericRequestId,
    gr.RequestTypeId,
    gr.EmployeeId,
    gr.CompanyId,
    gr.StatusId,
    gr.CreatedOn,
    gr.UpdatedOn,

    od.OnDutyId,
    od.InDateTime,
    od.OutDateTime,
    od.Latitude,
    od.Longitude,
    od.Reason,
    od.StatusId AS OnDutyStatusId,
    od.AppliedBy,
    od.AppliedAt,
    od.AppliedByInt,

    am.ApprovalId,
    am.ApproverId AS MasterApproverId,
    am.StatusId AS ApprovalStatusId,
    am.Comments,
    am.CreatedOn AS ApprovalCreatedOn,
    am.UpdatedOn AS ApprovalUpdatedOn,

    rt.RequestTypeName,
    rt.RequestTypeCode,

    emp.FullName AS EmployeeName,
    emp.WorkEmail,

    ca.ApproverId AS CustomApproverId,

    COALESCE(ea.FullName, ua.Name) AS ApproverName,
    COALESCE(ea.WorkEmail, ua.EmailOrPhone) AS ApproverEmail

FROM GenericRequestMaster gr
LEFT JOIN OnDuty od 
    ON od.OnDutyId = gr.ReferenceId 
   AND od.CompanyId = gr.CompanyId

LEFT JOIN OnDutyCustomApprovers ca 
    ON ca.OnDutyId = od.OnDutyId 
   AND ca.CompanyId = od.CompanyId

LEFT JOIN ApprovalMaster am 
    ON am.GenericRequestId = gr.GenericRequestId 
   AND am.CompanyId = gr.CompanyId
   AND am.IsActive = 1

LEFT JOIN RequestTypeMaster rt 
    ON rt.RequestTypeId = gr.RequestTypeId

LEFT JOIN Employees emp 
    ON emp.Id = gr.EmployeeId

OUTER APPLY (
    SELECT e.FullName, e.WorkEmail
    FROM Employees e
    WHERE e.Id = COALESCE(am.ApproverId, ca.ApproverId)
) ea

OUTER APPLY (
    SELECT u.Name, u.EmailOrPhone
    FROM Users u
    WHERE u.UserId = COALESCE(am.ApproverId, ca.ApproverId)
) ua

WHERE gr.CompanyId = @CompanyId
  AND gr.IsActive = 1
  AND rt.RequestTypeName = 'OnDuty'
  AND (
        am.ApproverId = @ApproverId
        OR ca.ApproverId = @ApproverId
      )
ORDER BY gr.CreatedOn DESC;";

                _logger.LogDebug("[DEBUG] Executing OnDuty approver query | ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);

                var result = await connection.QueryAsync<OnDutyRequestWithApprovalModel>(
                    sql, new { ApproverId = approverId, CompanyId = companyId });

                int count = result?.Count() ?? 0;

                if (count == 0)
                {
                    _logger.LogWarning("[WARN] No OnDuty records found | ApproverId={ApproverId}, CompanyId={CompanyId}", approverId, companyId);
                }
                else
                {
                    _logger.LogInformation("[INFO] Retrieved {Count} OnDuty records | ApproverId={ApproverId}, CompanyId={CompanyId}", count, approverId, companyId);
                }

                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Exception in GetAllOnDutyRequestsByApproverIdAsync | ApproverId={ApproverId}, CompanyId={CompanyId}",
                    approverId, companyId);
                throw;
            }
        }

        public async Task<List<ApprovalMasterModel>> GetApprovalsByGenericRequestIdAsync(int genericRequestId, int companyId)
        {
            using var connection = CreateConnection();
            string sql = @"
        SELECT * FROM ApprovalMaster 
        WHERE GenericRequestId = @GenericRequestId 
          AND CompanyId = @CompanyId
          AND IsActive = 1
        ORDER BY ApprovalId ASC";

            var result = await connection.QueryAsync<ApprovalMasterModel>(sql, new { GenericRequestId = genericRequestId, CompanyId = companyId });
            return result.ToList();
        }
        public async Task<List<ApprovalMasterModel>> GetApprovalsByRequestTypeAsync(int requestTypeId, int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = @"
            SELECT am.* 
            FROM ApprovalMaster am
            INNER JOIN GenericRequestMaster gr ON gr.GenericRequestId = am.GenericRequestId
            WHERE gr.RequestTypeId = @RequestTypeId 
              AND am.CompanyId = @CompanyId 
              AND am.IsActive = 1
            ORDER BY am.CreatedOn DESC";

                var result = await connection.QueryAsync<ApprovalMasterModel>(sql, new { RequestTypeId = requestTypeId, CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalsByRequestTypeAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<Dictionary<int, List<int>>> GetApproversByOnDutyIdsAsync(IEnumerable<int> onDutyIds)
        {
            using var connection = CreateConnection();
            string sql = @"
        SELECT gr.ReferenceId AS OnDutyID, am.ApproverId
        FROM ApprovalMaster am
        INNER JOIN GenericRequestMaster gr ON gr.GenericRequestId = am.GenericRequestId
        WHERE gr.ReferenceId IN @OnDutyIds AND am.IsActive = 1
    ";

            var result = await connection.QueryAsync<(int OnDutyID, int ApproverId)>(sql, new { OnDutyIds = onDutyIds });

            return result
                .GroupBy(x => x.OnDutyID)
                .ToDictionary(g => g.Key, g => g.Select(x => x.ApproverId).ToList());
        }

        public async Task<List<ApprovalMasterWithDetailsModel>> GetApprovalsByEmployeeIdAsync(int employeeId, int companyId)
        {
            _logger.LogInformation("[START] GetApprovalsByEmployeeIdAsync started | EmployeeId={EmployeeId}, CompanyId={CompanyId}", employeeId, companyId);

            try
            {
                using var connection = CreateConnection();

                string sql = @"
SELECT 
    am.ApprovalId,
    am.GenericRequestId,
    am.ApproverId,
    am.StatusId,
    am.Comments,
    am.CreatedOn,
    am.UpdatedOn,
    am.IsActive,
    am.CompanyId,

    gr.RequestTypeId,
    gr.EmployeeId AS RequestedByEmployeeId,

    rt.RequestTypeName,
    rt.RequestTypeCode,

    emp.FullName AS EmployeeName,
    emp.WorkEmail,

    COALESCE(ea.FullName, ua.Name) AS ApproverName,
    COALESCE(ea.WorkEmail, ua.EmailOrPhone) AS ApproverEmail

FROM ApprovalMaster am
INNER JOIN GenericRequestMaster gr ON gr.GenericRequestId = am.GenericRequestId
INNER JOIN RequestTypeMaster rt ON rt.RequestTypeId = gr.RequestTypeId
LEFT JOIN Employees emp ON emp.Id = gr.EmployeeId

OUTER APPLY (
    SELECT e.FullName, e.WorkEmail
    FROM Employees e
    WHERE e.Id = am.ApproverId
) ea

OUTER APPLY (
    SELECT u.Name, u.EmailOrPhone
    FROM Users u
    WHERE u.UserId = am.ApproverId
) ua

WHERE gr.EmployeeId = @EmployeeId
  AND am.CompanyId = @CompanyId
  AND am.IsActive = 1
ORDER BY am.CreatedOn DESC;";

                var result = await connection.QueryAsync<ApprovalMasterWithDetailsModel>(
                    sql, new { EmployeeId = employeeId, CompanyId = companyId });

                var list = result.ToList();

                _logger.LogInformation("[SUCCESS] Retrieved {Count} approval records for EmployeeId={EmployeeId}, CompanyId={CompanyId}", list.Count, employeeId, companyId);

                if (list.Count == 0)
                    _logger.LogWarning("[WARN] No approval records found for EmployeeId={EmployeeId}, CompanyId={CompanyId}", employeeId, companyId);

                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] GetApprovalsByEmployeeIdAsync failed | EmployeeId={EmployeeId}, CompanyId={CompanyId}", employeeId, companyId);
                throw;
            }
            finally
            {
                _logger.LogInformation("[END] GetApprovalsByEmployeeIdAsync finished | EmployeeId={EmployeeId}", employeeId);
            }
        }



    }
}
