using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApplyLeave;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApplyLeave
{
    public class EmployeeLeaveRepository : IEmployeeLeaveRepository
    {
        public async Task<EmployeeLeaveMaster> GetEmployeeLeaveByReferenceIdAsync(int referenceId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                const string sql = @"
                    SELECT * FROM EmployeeApplyLeaves 
                    WHERE ApplyLeaveId = @ReferenceId 
                      AND CompanyId = @CompanyId";

                return await connection.QueryFirstOrDefaultAsync<EmployeeLeaveMaster>(
                    sql,
                    new { ReferenceId = referenceId, CompanyId = companyId }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetEmployeeLeaveByReferenceIdAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task UpdateLeaveStatusAsync(int leaveId, int statusId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                const string sql = @"
                    UPDATE EmployeeApplyLeaves 
                    SET Status = @Status,
                        UpdatedOn = GETUTCDATE()
                    WHERE ApplyLeaveId = @LeaveId";

                var rowsAffected = await connection.ExecuteAsync(sql, new
                {
                    LeaveId = leaveId,
                    Status = statusId
                });

                Console.WriteLine($"[INFO] UpdateLeaveStatusAsync: Updated {rowsAffected} row(s) for LeaveId={leaveId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateLeaveStatusAsync failed for LeaveId={leaveId}: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeLeaveMaster>> GetAllEmployeeApplyLeaveBYIdAsync(int applyLeaveId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"SELECT * FROM EmployeeApplyLeaves WHERE ApplyLeaveId = @ApplyLeaveId AND CompanyId = @CompanyId";
                return await connection.QueryAsync<EmployeeLeaveMaster>(sql, new { ApplyLeaveId = applyLeaveId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllEmployeeApplyLeaveBYIdAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task UpdateEmployeeLeaveStatusAsync(EmployeeLeaveMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                const string sql = @"
                    UPDATE EmployeeApplyLeaves
                    SET Status = @Status,
                        UpdatedOn = @UpdatedOn
                    WHERE ApplyLeaveId = @ApplyLeaveId 
                      AND CompanyId = @CompanyId";

                await connection.ExecuteAsync(sql, new
                {
                    Status = model.Status,
                    UpdatedOn = model.UpdatedOn,
                    ApplyLeaveId = model.ApplyLeaveId,
                    CompanyId = model.CompanyId
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateEmployeeLeaveStatusAsync failed for ApplyLeaveId={model.ApplyLeaveId}: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task<int> CreateEmployeeApplyLeaveAsync(EmployeeLeaveMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", model.EmployeeId);
                parameters.Add("@CompanyId", model.CompanyId);
                parameters.Add("@LeaveTypeId", model.LeaveTypeId);
                parameters.Add("@LeaveName", model.LeaveName);
                parameters.Add("@LeaveCode", model.LeaveCode);
                parameters.Add("@FromDate", model.FromDate);
                parameters.Add("@ToDate", model.ToDate);
                parameters.Add("@Reason", model.Reason);
                parameters.Add("@Status", model.Status);
                parameters.Add("@ApprovedBy", model.ApprovedBy);
                parameters.Add("@SubmittedBy", model.SubmittedBy);
                parameters.Add("@CreatedOn", model.CreatedOn);
                parameters.Add("@UpdatedOn", model.UpdatedOn);

                Console.WriteLine("[DEBUG] CreateEmployeeApplyLeave Parameters:");
                foreach (var paramName in parameters.ParameterNames)
                {
                    Console.WriteLine($"{paramName} = {parameters.Get<object>(paramName)}");
                }

                var sql = @"
                    INSERT INTO EmployeeApplyLeaves(
                        EmployeeId, CompanyId, LeaveTypeId, LeaveName, LeaveCode, 
                        FromDate, ToDate, Reason, Status, ApprovedBy, SubmittedBy, CreatedOn, UpdatedOn)
                    VALUES(
                        @EmployeeId, @CompanyId, @LeaveTypeId, @LeaveName, @LeaveCode, 
                        @FromDate, @ToDate, @Reason, @Status, @ApprovedBy, @SubmittedBy, @CreatedOn, @UpdatedOn
                    );
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] Failed to create EmployeeApplyLeave:");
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

        public async Task<IEnumerable<int>> GetApproversByLeaveIdAsync(int applyLeaveId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT ApproverId FROM LeaveApproverMapping WHERE ApplyLeaveId = @ApplyLeaveId";
                return await connection.QueryAsync<int>(sql, new { ApplyLeaveId = applyLeaveId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApproversByLeaveIdAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task<IEnumerable<int>> GetApproversByLeaveEmployeeIdIdAsync(int employeeId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT ApproverId FROM LeaveApproverMapping WHERE EmployeeId = @EmployeeId and CompanyId = @CompanyId ";
                return await connection.QueryAsync<int>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApproversByLeaveEmployeeIdIdAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeLeaveMaster>> GetEmployeeLeavesByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"SELECT * FROM EmployeeApplyLeaves 
                    WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId";

                var leaves = await connection.QueryAsync<EmployeeLeaveMaster>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
                return leaves;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetEmployeeLeavesByEmployeeIdAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task AddApproverMappingAsync(int applyLeaveId, int approverId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"INSERT INTO LeaveApproverMapping (ApplyLeaveId, ApproverId)
                    VALUES (@ApplyLeaveId, @ApproverId)";
                await connection.ExecuteAsync(sql, new { ApplyLeaveId = applyLeaveId, ApproverId = approverId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] AddApproverMappingAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeLeaveMaster>> GetAllEmployeeApplyLeaveAsync()
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var sql = "SELECT * FROM EmployeeApplyLeaves";
                var result = await connection.QueryAsync<EmployeeLeaveMaster>(sql);
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] Failed to retrieve EmployeeApplyLeaves:");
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
    }
}
 