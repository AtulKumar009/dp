using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Expenses;
using HIT.DAL.Models.Expenses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Expenses
{
    public class ExpenseDetailsRepository : BaseRepository, IExpenseDetailsRepository
    {
        public async Task<List<ExpenseDetails>> GetExpenseDetailsByEmployeeIdAsync(int employeeId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", employeeId);
            parameters.Add("@CompanyId", companyId);

            const string sql = @"
        SELECT *
        FROM ExpenseDetails
        WHERE CreatedBy = @EmployeeId
          AND CompanyId = @CompanyId
        ORDER BY CreatedOn DESC;";

            var expenseDetailsList = (await conn.QueryAsync<ExpenseDetails>(sql, parameters)).ToList();

            // Batch fetch all custom approvers for these expense detail IDs
            if (expenseDetailsList.Any())
            {
                var ids = expenseDetailsList.Select(x => x.ExpenseDetailsId).ToArray();
                const string approverSql = @"
            SELECT ExpenseDetailsId, ApproverId
            FROM ExpenseCustomApprovers
            WHERE ExpenseDetailsId IN @Ids";
                var approverMap = (await conn.QueryAsync<(int ExpenseDetailsId, int ApproverId)>(approverSql, new { Ids = ids }))
                    .GroupBy(x => x.ExpenseDetailsId)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.ApproverId).ToList());

                foreach (var item in expenseDetailsList)
                {
                    item.CustomApproverIds = approverMap.TryGetValue(item.ExpenseDetailsId, out var userList) ? userList : new List<int>();
                }
            }

            return expenseDetailsList;
        }

        public async Task<int> CreateExpenseDetailsAsync(ExpenseDetails expenseDetails)
        {
            if (expenseDetails == null)
                throw new ArgumentNullException(nameof(expenseDetails));

            try
            {
                using var conn = DbContextHelper.GetConnection();

                // 1️⃣ Insert ExpenseDetails
                var parameters = new DynamicParameters();
                parameters.Add("@HeaderId", expenseDetails.HeaderId);
                parameters.Add("@ExpenseDetailsName", expenseDetails.ExpenseDetailsName);
                parameters.Add("@ExpenseDate", expenseDetails.ExpenseDate);
                parameters.Add("@ExpenseLastDate", expenseDetails.ExpenseLastDate);
                parameters.Add("@Amount", expenseDetails.Amount);
                parameters.Add("@Description", expenseDetails.Description);
                parameters.Add("@FileName", expenseDetails.FileName);
                parameters.Add("@FilePath", expenseDetails.FilePath);
                parameters.Add("@FileType", expenseDetails.FileType);
                parameters.Add("@CompanyId", expenseDetails.CompanyId);
                parameters.Add("@CreatedBy", expenseDetails.CreatedBy);
                parameters.Add("@CreatedOn", expenseDetails.CreatedOn);
                parameters.Add("@StatusId", expenseDetails.StatusId);

                const string sql = @"
            INSERT INTO ExpenseDetails
            (
                HeaderId,
                ExpenseDetailsName,
                ExpenseDate,
                ExpenseLastDate,
                Amount,
                Description,
                FileName,
                FilePath,
                FileType,
                CompanyId,
                CreatedBy,
                CreatedOn,
                StatusId
            )
            VALUES
            (
                @HeaderId,
                @ExpenseDetailsName,
                @ExpenseDate,
                @ExpenseLastDate,
                @Amount,               
                @Description,
                @FileName,
                @FilePath,
                @FileType,
                @CompanyId,
                @CreatedBy,
                @CreatedOn,
                @StatusId
            );
            SELECT CAST(SCOPE_IDENTITY() as int);";
                var expenseDetailsId = await conn.QuerySingleAsync<int>(sql, parameters);

                // 2️⃣ Insert custom approvers in join table
                if (expenseDetails.CustomApproverIds != null && expenseDetails.CustomApproverIds.Any())
                {
                    const string approverSql = @"
                INSERT INTO ExpenseCustomApprovers
                (ExpenseDetailsId, ApproverId)
                VALUES (@ExpenseDetailsId, @ApproverId);";
                    foreach (var approverId in expenseDetails.CustomApproverIds)
                    {
                        await conn.ExecuteAsync(approverSql, new { ExpenseDetailsId = expenseDetailsId, ApproverId = approverId });
                    }
                }

                return expenseDetailsId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating ExpenseDetails: {ex.Message}", ex);
            }
        }

        public async Task UpdateExpenseStatusAsync(int expenseDetailsId, int statusId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@ExpenseDetailsId", expenseDetailsId);
            parameters.Add("@StatusId", statusId);
            parameters.Add("@CompanyId", companyId);

            const string sql = @"
        UPDATE ExpenseDetails
        SET StatusId = @StatusId
        WHERE ExpenseDetailsId = @ExpenseDetailsId AND CompanyId = @CompanyId;
    ";

            await conn.ExecuteAsync(sql, parameters);
        }

        public async Task<ExpenseDetails?> GetExpenseDetailsByIdAsync(int expenseDetailsId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@ExpenseDetailsId", expenseDetailsId);
                parameters.Add("@CompanyId", companyId);

                const string sql = @"
            SELECT *
            FROM ExpenseDetails
            WHERE ExpenseDetailsId = @ExpenseDetailsId
              AND CompanyId = @CompanyId;";

                var expenseDetails = await conn.QuerySingleOrDefaultAsync<ExpenseDetails>(sql, parameters);

                // Load custom approvers from join table as List<int>
                if (expenseDetails != null)
                {
                    const string approverSql = @"
                SELECT ApproverId
                FROM ExpenseCustomApprovers
                WHERE ExpenseDetailsId = @ExpenseDetailsId;";
                    expenseDetails.CustomApproverIds = (await conn.QueryAsync<int>(
                        approverSql, new { ExpenseDetailsId = expenseDetailsId })).ToList();
                }

                return expenseDetails;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching ExpenseDetails by ID {expenseDetailsId}: {ex.Message}", ex);
            }
        }

        public async Task<List<ExpenseDetails>> GetAllExpenseDetailsAsync(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);

                const string sql = @"
            SELECT *
            FROM ExpenseDetails
            WHERE CompanyId = @CompanyId
            ORDER BY CreatedOn DESC;";

                var expenseDetailsList = (await conn.QueryAsync<ExpenseDetails>(sql, parameters)).ToList();

                // Batch fetch all custom approvers for these expenses
                if (expenseDetailsList.Any())
                {
                    var ids = expenseDetailsList.Select(x => x.ExpenseDetailsId).ToArray();
                    const string approverSql = @"
                SELECT ExpenseDetailsId, ApproverId
                FROM ExpenseCustomApprovers
                WHERE ExpenseDetailsId IN @Ids";
                    var approverMap = (await conn.QueryAsync<(int ExpenseDetailsId, int ApproverId)>(approverSql, new { Ids = ids }))
                        .GroupBy(x => x.ExpenseDetailsId)
                        .ToDictionary(g => g.Key, g => g.Select(x => x.ApproverId).ToList());

                    foreach (var item in expenseDetailsList)
                        item.CustomApproverIds = approverMap.TryGetValue(item.ExpenseDetailsId, out var list) ? list : new List<int>();
                }

                return expenseDetailsList;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all ExpenseDetails for CompanyId {companyId}: {ex.Message}", ex);
            }
        }
    }
}
