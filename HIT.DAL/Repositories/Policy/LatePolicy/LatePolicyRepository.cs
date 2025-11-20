using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.LatePolicy;
using HIT.DAL.Models.Policy.Attendance;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.LatePolicy
{
    public class LatePolicyRepository : ILatePolicyRepository
    {
        private readonly ILogger<LatePolicyRepository> _logger;
        public LatePolicyRepository(ILogger<LatePolicyRepository> logger)
        {
            _logger = logger;
        }
        public async Task<int> CreateLatePolicyAsync(LatePolicyMaster latePolicy)
        {
            using var connection = DbContextHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                if (latePolicy.EffectiveFrom < (DateTime)SqlDateTime.MinValue)
                    latePolicy.EffectiveFrom = DateTime.Now;
                if (latePolicy.EffectiveTo < (DateTime)SqlDateTime.MinValue)
                    latePolicy.EffectiveTo = DateTime.Now;

                if (latePolicy.CreatedOn == default)
                    latePolicy.CreatedOn = DateTime.Now;

                var sql = @"
                    INSERT INTO LatePolicyMaster
                    (
                        PolicyName, Description, EffectiveFrom, EffectiveTo, IsActive,
                        GraceMinutesPerDay, MaxGraceOccurrences, LateThresholdMinutes, MaxLateAllowedPerMonth,
                        DeductHalfDay, DeductFullDay, DeductionAmount, DeductionType,
                        AutoAdjustWithLeave, AllowCompOffAdjustment, LeaveAdjustmentPriority,
                        EscalationLevel, NotifyManager, NotifyHR, NotifyPayroll,
                        AllowWorkFromHomeAdjustment, AllowShiftSwap,
                        CreatedBy, CreatedOn, CompanyId
                    )
                    VALUES
                    (
                        @PolicyName, @Description, @EffectiveFrom, @EffectiveTo, @IsActive,
                        @GraceMinutesPerDay, @MaxGraceOccurrences, @LateThresholdMinutes, @MaxLateAllowedPerMonth,
                        @DeductHalfDay, @DeductFullDay, @DeductionAmount, @DeductionType,
                        @AutoAdjustWithLeave, @AllowCompOffAdjustment, @LeaveAdjustmentPriority,
                        @EscalationLevel, @NotifyManager, @NotifyHR, @NotifyPayroll,
                        @AllowWorkFromHomeAdjustment, @AllowShiftSwap,
                        @CreatedBy, @CreatedOn, @CompanyId
                    );
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var newPolicyId = await connection.QuerySingleAsync<int>(sql, latePolicy, transaction: transaction);

                async Task BulkInsertAsync<T>(string tableName, string[] columns, IEnumerable<T> items, Func<T, object[]> selector)
                {
                    if (items == null) return;

                    var table = new DataTable();
                    foreach (var col in columns)
                        table.Columns.Add(col);

                    foreach (var item in items)
                        table.Rows.Add(selector(item));

                    if (table.Rows.Count > 0)
                    {
                        using var bulkCopy = new SqlBulkCopy((SqlConnection)connection, SqlBulkCopyOptions.Default, (SqlTransaction)transaction)
                        {
                            DestinationTableName = $"dbo.{tableName}"
                        };

                        foreach (var col in columns)
                            bulkCopy.ColumnMappings.Add(col, col);

                        await bulkCopy.WriteToServerAsync(table);
                    }
                }

                // Child mappings
                await BulkInsertAsync("LatePolicyWorkType", new[] { "LatePolicyId", "WorkTypeId" },
                    latePolicy.WorkTypes, wt => new object[] { newPolicyId, wt.WorkTypeId });

                await BulkInsertAsync("LatePolicyShift", new[] { "LatePolicyId", "ShiftId" },
                    latePolicy.Shifts, s => new object[] { newPolicyId, s.ShiftId });

                await BulkInsertAsync("LatePolicyDepartment", new[] { "LatePolicyId", "DepartmentId" },
                    latePolicy.Departments, d => new object[] { newPolicyId, d.DepartmentId });

                await BulkInsertAsync("LatePolicyLocation", new[] { "LatePolicyId", "WorkLocationId" },
                    latePolicy.Locations, l => new object[] { newPolicyId, l.WorkLocationId });

                transaction.Commit();
                return newPolicyId;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception($"Error creating Late Policy: {ex.Message}", ex);
            }
        }

        public async Task<LatePolicyMaster?> GetLatePolicyByIdAsync(int policyId, int companyId)
        {
            using var connection = DbContextHelper.GetConnection();

            var sql = @"
                SELECT * FROM LatePolicyMaster WHERE LatePolicyId = @PolicyId AND CompanyId = @CompanyId;
                SELECT * FROM LatePolicyShift WHERE LatePolicyId = @PolicyId;
                SELECT * FROM LatePolicyWorkType WHERE LatePolicyId = @PolicyId;
                SELECT * FROM LatePolicyDepartment WHERE LatePolicyId = @PolicyId;
                SELECT * FROM LatePolicyLocation WHERE LatePolicyId = @PolicyId;
            ";

            using var multi = await connection.QueryMultipleAsync(sql, new { PolicyId = policyId, CompanyId = companyId });

            var policy = await multi.ReadFirstOrDefaultAsync<LatePolicyMaster>();
            if (policy == null) return null;

            policy.Shifts = multi.Read<LatePolicyShift>().AsList();
            policy.WorkTypes = multi.Read<LatePolicyWorkType>().AsList();
            policy.Departments = multi.Read<LatePolicyDepartment>().AsList();
            policy.Locations = multi.Read<LatePolicyLocation>().AsList();

            return policy;
        }

        public async Task<IEnumerable<LatePolicyMaster>> GetAllLatePoliciesWithDetailsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // 1️⃣ Get master policies
                var masters = (await connection.QueryAsync<LatePolicyMaster>(@"
            SELECT * FROM LatePolicyMaster 
            WHERE CompanyId = @CompanyId 
            ORDER BY CreatedOn DESC",
                    new { CompanyId = companyId })).ToList();

                if (!masters.Any())
                    return masters;

                var ids = masters.Select(x => x.LatePolicyId).ToList();

                // 2️⃣ Get child records in bulk
                var sqlChild = @"
            SELECT * FROM LatePolicyShift WHERE LatePolicyId IN @Ids;
            SELECT * FROM LatePolicyWorkType WHERE LatePolicyId IN @Ids;
            SELECT * FROM LatePolicyDepartment WHERE LatePolicyId IN @Ids;
            SELECT * FROM LatePolicyLocation WHERE LatePolicyId IN @Ids;
        ";

                using var multi = await connection.QueryMultipleAsync(sqlChild, new { Ids = ids });

                var shifts = multi.Read<LatePolicyShift>().ToList();
                var workTypes = multi.Read<LatePolicyWorkType>().ToList();
                var departments = multi.Read<LatePolicyDepartment>().ToList();
                var locations = multi.Read<LatePolicyLocation>().ToList();

                // 3️⃣ Attach children to their parent
                foreach (var policy in masters)
                {
                    policy.Shifts = shifts.Where(s => s.LatePolicyId == policy.LatePolicyId).ToList();
                    policy.WorkTypes = workTypes.Where(w => w.LatePolicyId == policy.LatePolicyId).ToList();
                    policy.Departments = departments.Where(d => d.LatePolicyId == policy.LatePolicyId).ToList();
                    policy.Locations = locations.Where(l => l.LatePolicyId == policy.LatePolicyId).ToList();
                }

                return masters;
            }
            catch (SqlException ex)
            {
                // Log full details for YOU (developer)
                _logger.LogError(ex, "SQL error while fetching Late Policies for CompanyId {CompanyId}", companyId);

                // Throw simplified message for Service layer
                throw new Exception("Database error while loading late policy data. Please try again or contact support.");
            }
            catch (Exception ex)
            {
                // Log full exception for debugging
                _logger.LogError(ex, "Unexpected error in Late Policy repository.");

                // Message propagated to service layer
                throw new Exception("Something went wrong while loading late policy details.");
            }
        }
        public async Task<LatePolicyMaster?> GetActiveLatePolicyByIdAsync(int latePolicyId, DateTime attendanceDate)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"
        SELECT TOP 1 *
        FROM LatePolicyMaster
        WHERE LatePolicyId = @LatePolicyId
          AND IsActive = 1
          AND CAST(EffectiveFrom AS DATE) <= CAST(@AttendanceDate AS DATE)
          AND (EffectiveTo IS NULL OR CAST(EffectiveTo AS DATE) >= CAST(@AttendanceDate AS DATE));";

            return await connection.QueryFirstOrDefaultAsync<LatePolicyMaster>(
                sql, new { LatePolicyId = latePolicyId, AttendanceDate = attendanceDate });
        }

        public async Task<LatePolicyMaster?> GetActiveLatePolicyForEmployeeAsync(int employeeId, DateTime attendanceDate, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
            SELECT TOP 1 lp.*
            FROM LatePolicyMaster lp
            INNER JOIN EmployeeLatePolicy elp
                ON elp.LatePolicyId = lp.LatePolicyId
                AND elp.EmployeeId = @EmployeeId
                AND elp.CompanyId = @CompanyId
            WHERE lp.IsActive = 1
              AND lp.CompanyId = @CompanyId
              AND lp.EffectiveFrom <= @AttendanceDate
              AND (lp.EffectiveTo IS NULL OR lp.EffectiveTo >= @AttendanceDate)
            ORDER BY lp.EffectiveFrom DESC;";

                var policy = await connection.QueryFirstOrDefaultAsync<LatePolicyMaster>(
                    sql, new { EmployeeId = employeeId, AttendanceDate = attendanceDate, CompanyId = companyId });

                if (policy == null)
                    _logger.LogInformation("No active late policy found in DB for Employee={Emp}, Date={Date}, Company={Company}",
                        employeeId, attendanceDate, companyId);

                return policy;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching active late policy for Employee={Emp} on {Date}", employeeId, attendanceDate);
                throw;
            }
        }

        // ✅ UPDATED METHOD — includes companyId & updatedBy
        public async Task<bool> UpdateLatePolicyAsync(LatePolicyMaster latePolicy, int companyId, int updatedBy)
        {
            using var connection = DbContextHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                var sql = @"
                    UPDATE LatePolicyMaster SET
                        PolicyName = @PolicyName,
                        Description = @Description,
                        EffectiveFrom = @EffectiveFrom,
                        EffectiveTo = @EffectiveTo,
                        IsActive = @IsActive,
                        GraceMinutesPerDay = @GraceMinutesPerDay,
                        MaxGraceOccurrences = @MaxGraceOccurrences,
                        LateThresholdMinutes = @LateThresholdMinutes,
                        MaxLateAllowedPerMonth = @MaxLateAllowedPerMonth,
                        DeductHalfDay = @DeductHalfDay,
                        DeductFullDay = @DeductFullDay,
                        DeductionAmount = @DeductionAmount,
                        DeductionType = @DeductionType,
                        AutoAdjustWithLeave = @AutoAdjustWithLeave,
                        AllowCompOffAdjustment = @AllowCompOffAdjustment,
                        LeaveAdjustmentPriority = @LeaveAdjustmentPriority,
                        EscalationLevel = @EscalationLevel,
                        NotifyManager = @NotifyManager,
                        NotifyHR = @NotifyHR,
                        NotifyPayroll = @NotifyPayroll,
                        AllowWorkFromHomeAdjustment = @AllowWorkFromHomeAdjustment,
                        AllowShiftSwap = @AllowShiftSwap,
                        UpdatedBy = @UpdatedBy,
                        UpdatedOn = GETDATE()
                    WHERE LatePolicyId = @LatePolicyId AND CompanyId = @CompanyId";

                int rows = await connection.ExecuteAsync(sql, new
                {
                    latePolicy.PolicyName,
                    latePolicy.Description,
                    latePolicy.EffectiveFrom,
                    latePolicy.EffectiveTo,
                    latePolicy.IsActive,
                    latePolicy.GraceMinutesPerDay,
                    latePolicy.MaxGraceOccurrences,
                    latePolicy.LateThresholdMinutes,
                    latePolicy.MaxLateAllowedPerMonth,
                    latePolicy.DeductHalfDay,
                    latePolicy.DeductFullDay,
                    latePolicy.DeductionAmount,
                    latePolicy.DeductionType,
                    latePolicy.AutoAdjustWithLeave,
                    latePolicy.AllowCompOffAdjustment,
                    latePolicy.LeaveAdjustmentPriority,
                    latePolicy.EscalationLevel,
                    latePolicy.NotifyManager,
                    latePolicy.NotifyHR,
                    latePolicy.NotifyPayroll,
                    latePolicy.AllowWorkFromHomeAdjustment,
                    latePolicy.AllowShiftSwap,
                    latePolicy.LatePolicyId,
                    CompanyId = companyId,
                    UpdatedBy = updatedBy
                }, transaction);

                // Delete & reinsert child mappings
                string[] childTables = { "LatePolicyShift", "LatePolicyWorkType", "LatePolicyDepartment", "LatePolicyLocation" };
                foreach (var table in childTables)
                    await connection.ExecuteAsync($"DELETE FROM {table} WHERE LatePolicyId = @LatePolicyId", new { latePolicy.LatePolicyId }, transaction);

                async Task InsertChildAsync(string table, string column, IEnumerable<int> ids)
                {
                    if (ids == null) return;
                    foreach (var id in ids)
                    {
                        await connection.ExecuteAsync(
                            $"INSERT INTO {table} (LatePolicyId, {column}) VALUES (@LatePolicyId, @Id)",
                            new { LatePolicyId = latePolicy.LatePolicyId, Id = id }, transaction);
                    }
                }

                await InsertChildAsync("LatePolicyShift", "ShiftId", latePolicy.Shifts?.Select(s => s.ShiftId));
                await InsertChildAsync("LatePolicyWorkType", "WorkTypeId", latePolicy.WorkTypes?.Select(w => w.WorkTypeId));
                await InsertChildAsync("LatePolicyDepartment", "DepartmentId", latePolicy.Departments?.Select(d => d.DepartmentId));
                await InsertChildAsync("LatePolicyLocation", "WorkLocationId", latePolicy.Locations?.Select(l => l.WorkLocationId));

                transaction.Commit();
                return rows > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> DeleteLatePolicyAsync(int policyId, int companyId)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = "DELETE FROM LatePolicyMaster WHERE LatePolicyId = @PolicyId AND CompanyId = @CompanyId";
            int rows = await connection.ExecuteAsync(sql, new { PolicyId = policyId, CompanyId = companyId });
            return rows > 0;
        }

        public async Task<bool> ToggleActiveStatusAsync(int policyId, bool isActive, int companyId)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = "UPDATE LatePolicyMaster SET IsActive = @IsActive WHERE LatePolicyId = @PolicyId AND CompanyId = @CompanyId";
            int rows = await connection.ExecuteAsync(sql, new { PolicyId = policyId, IsActive = isActive, CompanyId = companyId });
            return rows > 0;
        }

        public async Task AssignPolicyToEmployeesAsync(int policyId, IEnumerable<int> employeeIds, int companyId)
        {
            using var connection = DbContextHelper.GetConnection();
            foreach (var empId in employeeIds)
            {
                await connection.ExecuteAsync(@"
                    IF NOT EXISTS (SELECT 1 FROM EmployeeLatePolicy WHERE EmployeeId = @EmpId AND LatePolicyId = @PolicyId)
                    INSERT INTO EmployeeLatePolicy (EmployeeId, LatePolicyId, CompanyId, AssignedOn)
                    VALUES (@EmpId, @PolicyId, @CompanyId, GETDATE())",
                    new { EmpId = empId, PolicyId = policyId, CompanyId = companyId });
            }
        }

        public async Task RemovePolicyFromEmployeesAsync(int policyId, IEnumerable<int> employeeIds, int companyId)
        {
            using var connection = DbContextHelper.GetConnection();
            await connection.ExecuteAsync(@"
                DELETE FROM EmployeeLatePolicy
                WHERE LatePolicyId = @PolicyId AND CompanyId = @CompanyId AND EmployeeId IN @EmployeeIds",
                new { PolicyId = policyId, CompanyId = companyId, EmployeeIds = employeeIds });
        }
    }
}
