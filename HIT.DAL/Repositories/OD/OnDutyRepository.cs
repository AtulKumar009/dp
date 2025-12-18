using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.OD;
using HIT.DAL.Models.OD;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.OD
{
    public class OnDutyRepository : BaseRepository, IOnDutyRepository
    {
        private readonly ILogger<OnDutyRepository> _logger;

        public OnDutyRepository(ILogger<OnDutyRepository> logger)
        {
            _logger = logger;
        }
        public async Task UpdateOnDutyStatusAsync(int onDutyId, int statusId)
        {
            try
            {
                Console.WriteLine($"[INFO] UpdateOnDutyStatusAsync called for OnDutyId={onDutyId}, StatusId={statusId}");

                using var connection = DbContextHelper.GetConnection();
                const string sql = @"
            UPDATE OnDuty 
            SET StatusId = @StatusId
            WHERE OnDutyID = @OnDutyID";  // ✅ Removed UpdatedOn

                var rowsAffected = await connection.ExecuteAsync(sql, new
                {
                    OnDutyID = onDutyId,
                    StatusId = statusId
                });

                if (rowsAffected == 0)
                {
                    Console.WriteLine($"[WARNING] No rows updated for OnDutyId={onDutyId}. Record may not exist.");
                }
                else
                {
                    Console.WriteLine($"[INFO] ✅ UpdateOnDutyStatusAsync: Updated {rowsAffected} row(s) for OnDutyId={onDutyId}, StatusId={statusId}");
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[ERROR] ❌ SQL Error in UpdateOnDutyStatusAsync for OnDutyId={onDutyId}");
                Console.WriteLine($"[ERROR] SQL Error Number: {sqlEx.Number}");
                Console.WriteLine($"[ERROR] SQL Error Message: {sqlEx.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {sqlEx.StackTrace}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ❌ UpdateOnDutyStatusAsync failed for OnDutyId={onDutyId}");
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

        public async Task UpdateOnDutyStatusByGenericRequestIdAsync(int genericRequestId, int statusId)
        {
            _logger.LogInformation("UpdateOnDutyStatusByGenericRequestIdAsync: Updating OnDuty status for GenericRequestId={GenericRequestId}", genericRequestId);

            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
            UPDATE od
            SET od.StatusId = @StatusId
            FROM OnDuty od
            INNER JOIN GenericRequestMaster gm 
                ON gm.ReferenceId = od.OnDutyID
            WHERE gm.GenericRequestId = @GenericRequestId;
        ";

                await connection.ExecuteAsync(sql, new { GenericRequestId = genericRequestId, StatusId = statusId });

                _logger.LogInformation("UpdateOnDutyStatusByGenericRequestIdAsync: Successfully updated status to {StatusId} for GenericRequestId={GenericRequestId}",
                    statusId, genericRequestId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateOnDutyStatusByGenericRequestIdAsync: Failed for GenericRequestId={GenericRequestId}", genericRequestId);
                throw;
            }
        }
        public async Task<OnDuty?> GetonDutyById(int onDutyId, int companyId)
        {
            _logger.LogInformation("GetonDutyById: Fetching OnDutyId={OnDutyId}, CompanyId={CompanyId}", onDutyId, companyId);

            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM OnDuty 
                    WHERE OnDutyId = @onDutyId 
                      AND IsActive = 1 
                      AND CompanyId = @CompanyId
                ";

                var result = await connection.QueryFirstOrDefaultAsync<OnDuty>(sql, new { onDutyId, CompanyId = companyId });

                if (result == null)
                    _logger.LogWarning("GetonDutyById: No record found for OnDutyId={OnDutyId}", onDutyId);
                else
                    _logger.LogInformation("GetonDutyById: Successfully retrieved OnDutyId={OnDutyId}", onDutyId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetonDutyById: Failed for OnDutyId={OnDutyId}, CompanyId={CompanyId}", onDutyId, companyId);
                throw;
            }
        }

        public async Task<List<OnDuty>> GetAllOnDutyAsync(int companyId)
        {
            _logger.LogInformation("GetAllOnDutyAsync: Fetching for CompanyId={CompanyId}", companyId);

            try
            {
                using var conn = DbContextHelper.GetConnection();
                var query = "SELECT * FROM OnDuty WHERE CompanyId = @CompanyId ORDER BY InDateTime DESC";
                var result = await conn.QueryAsync<OnDuty>(query, new { CompanyId = companyId });

                _logger.LogInformation("GetAllOnDutyAsync: Retrieved {Count} records", result.Count());

                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllOnDutyAsync: Failed for CompanyId={CompanyId}", companyId);
                throw;
            }
        }

        public async Task<int> CreateOnDutyAsync(OnDuty onDuty)
        {
            _logger.LogInformation("CreateOnDutyAsync: Creating OnDuty for CompanyId={CompanyId}, AppliedBy={AppliedBy}",
                onDuty.CompanyId, onDuty.AppliedBy);

            try
            {
                using var connection = DbContextHelper.GetConnection();
                if (connection.State != System.Data.ConnectionState.Open)
                    connection.Open();
                using var transaction = connection.BeginTransaction(); // 🔐 ensure atomic insert

                // Step 1️⃣ - Insert into OnDuty table
                var parameters = new DynamicParameters();
                parameters.Add("@InDateTime", onDuty.InDateTime);
                parameters.Add("@OutDateTime", onDuty.OutDateTime);
                parameters.Add("@Latitude", onDuty.Latitude);
                parameters.Add("@Longitude", onDuty.Longitude);
                parameters.Add("@Reason", onDuty.Reason);
                parameters.Add("@IsActive", onDuty.IsActive);
                parameters.Add("@StatusId", onDuty.StatusId);
                parameters.Add("@AppliedBy", onDuty.AppliedBy);
                parameters.Add("@AppliedAt", onDuty.AppliedAt);
                parameters.Add("@CompanyId", onDuty.CompanyId);
                parameters.Add("@AppliedByInt", onDuty.AppliedByInt);

                const string insertOnDutySql = @"
            INSERT INTO OnDuty
                (InDateTime, OutDateTime, Latitude, Longitude, Reason, IsActive, StatusId, AppliedBy, AppliedAt, CompanyId, AppliedByInt)
            OUTPUT INSERTED.OnDutyId
            VALUES
                (@InDateTime, @OutDateTime, @Latitude, @Longitude, @Reason, @IsActive, @StatusId, @AppliedBy, @AppliedAt, @CompanyId, @AppliedByInt);
        ";

                int onDutyId = await connection.ExecuteScalarAsync<int>(insertOnDutySql, parameters, transaction);
                _logger.LogInformation("CreateOnDutyAsync: Successfully created OnDutyId={OnDutyId}", onDutyId);

                // Step 2️⃣ - Insert Custom Approvers (if any)
                if (onDuty.CustomApproverIds != null && onDuty.CustomApproverIds.Any())
                {
                    _logger.LogInformation("CreateOnDutyAsync: Inserting {Count} custom approvers for OnDutyId={OnDutyId}",
                        onDuty.CustomApproverIds.Count, onDutyId);

                    const string insertApproverSql = @"
                INSERT INTO OnDutyCustomApprovers (OnDutyId, ApproverId, CompanyId, CreatedOn)
                VALUES (@OnDutyId, @ApproverId, @CompanyId, GETDATE());
            ";

                    foreach (var approverId in onDuty.CustomApproverIds)
                    {
                        await connection.ExecuteAsync(insertApproverSql, new
                        {
                            OnDutyId = onDutyId,
                            ApproverId = approverId,
                            onDuty.CompanyId
                        }, transaction);
                    }

                    _logger.LogInformation("CreateOnDutyAsync: Successfully inserted custom approvers for OnDutyId={OnDutyId}", onDutyId);
                }
                else
                {
                    _logger.LogInformation("CreateOnDutyAsync: No custom approvers provided, default approval rules will apply.");
                }

                // Step 3️⃣ - Commit transaction
                transaction.Commit();

                return onDutyId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateOnDutyAsync: Failed for CompanyId={CompanyId}, AppliedBy={AppliedBy}",
                    onDuty.CompanyId, onDuty.AppliedBy);
                throw;
            }
        }



        public async Task<IEnumerable<int>> GetApproversByOnDutyIdAsync(int onDutyId)
        {
            _logger.LogInformation("GetApproversByOnDutyIdAsync: Fetching approvers for OnDutyId={OnDutyId}", onDutyId);

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    SELECT am.ApproverId
                    FROM ApprovalMaster am
                    INNER JOIN GenericRequestMaster gm ON gm.GenericRequestId = am.GenericRequestId
                    INNER JOIN OnDuty od 
                        ON od.AppliedByInt = gm.EmployeeId
                       AND od.CompanyId = gm.CompanyId
                       AND CAST(od.AppliedAt AS DATE) = CAST(gm.CreatedOn AS DATE)
                    WHERE od.OnDutyID = @OnDutyID
                      AND am.IsActive = 1
                ";

                var approvers = await connection.QueryAsync<int>(sql, new { OnDutyID = onDutyId });

                _logger.LogInformation("GetApproversByOnDutyIdAsync: Found {Count} approvers for OnDutyId={OnDutyId}",
                    approvers.Count(), onDutyId);

                return approvers;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetApproversByOnDutyIdAsync: Failed for OnDutyId={OnDutyId}", onDutyId);
                throw;
            }
        }
    }
}
