using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Expenses;
using HIT.DAL.Models.Expenses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Expenses
{
    public class HeadersRepository : BaseRepository, IHeadersRepository
    {
        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }

        public async Task<int> CreateHeaderAsync(Headers header, List<int> allowedUserIds)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    using var trx = connection.BeginTransaction();

                    // 1. Insert header and get new headerId
                    var parameters = new DynamicParameters();
                    parameters.Add("@HeaderName", header.HeaderName);
                    parameters.Add("@CompanyId", header.CompanyId);
                    parameters.Add("@Description", header.Description);
                    parameters.Add("@MaxAllowedAmount", header.MaxAllowedAmount);
                    parameters.Add("@CreatedAt", header.CreatedAt);
                    parameters.Add("@CreatedBy", header.CreatedBy);

                    const string headerSql = @"
                INSERT INTO Headers
                (
                    HeaderName,
                    MaxAllowedAmount,
                    CompanyId,
                    CreatedAt,
                    CreatedBy,
                    Description
                )
                VALUES
                (
                    @HeaderName,
                    @MaxAllowedAmount,
                    @CompanyId,
                    @CreatedAt,
                    @CreatedBy,
                    @Description
                );
                SELECT CAST(SCOPE_IDENTITY() as int);";

                    var headerId = await connection.QuerySingleAsync<int>(headerSql, parameters, trx);

                    // 2. Fetch all valid Employee IDs for this company (for pre-check)
                    var validEmployeeIds = new HashSet<int>(
                        connection.Query<int>("SELECT Id FROM Employees WHERE CompanyId = @CompanyId", new { CompanyId = header.CompanyId }, trx)
                    );

                    // 3. Insert mapped allowed employees only
                    const string userSql = @"
                INSERT INTO HeaderAllowedUsers
                (HeaderId, EmployeeId)
                VALUES (@HeaderId, @EmployeeId);";
                    foreach (var employeeId in allowedUserIds ?? new List<int>())
                    {
                        if (!validEmployeeIds.Contains(employeeId))
                            throw new Exception($"EmployeeId {employeeId} does not exist in Employees table for company {header.CompanyId}.");
                        await connection.ExecuteAsync(userSql, new { HeaderId = headerId, EmployeeId = employeeId }, trx);
                    }

                    trx.Commit();
                    return headerId;
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateHeaderAsync] Error when creating header: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine("[InnerException] " + ex.InnerException.Message);

                throw new Exception($"Failed to create header: {ex.Message}", ex);
            }
        }
        public async Task<Headers?> GetHeaderByIdAsync(int headerId, int companyId)
        {
            return await WithConnectionAsync(async connection =>
            {
                const string headerSql = @"
                    SELECT *
                    FROM Headers
                    WHERE HeaderId = @HeaderId
                      AND CompanyId = @CompanyId;";
                var header = await connection.QuerySingleOrDefaultAsync<Headers>(
                    headerSql, new { HeaderId = headerId, CompanyId = companyId });

                if (header == null) return null;

                // Use EmployeeId here!
                const string usersSql = @"
                    SELECT EmployeeId
                    FROM HeaderAllowedUsers
                    WHERE HeaderId = @HeaderId;";
                header.AllowedToUserIds = (await connection.QueryAsync<int>(
                    usersSql, new { HeaderId = headerId })).ToList();

                return header;
            });
        }
        public async Task<List<Headers>> GetHeadersByEmployeeIdAsync(int companyId, int employeeId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = @"
                SELECT h.*
                FROM Headers h
                INNER JOIN HeaderAllowedUsers hau ON h.HeaderId = hau.HeaderId
                WHERE hau.EmployeeId = @EmployeeId AND h.CompanyId = @CompanyId
                ORDER BY h.HeaderName;";

                    var headers = (await connection.QueryAsync<Headers>(sql, new { CompanyId = companyId, EmployeeId = employeeId })).ToList();

                    return headers;
                });
            }
            catch(Exception ex) 
            {
                Console.WriteLine("[ERROR] GetHeadersByEmployeeIdAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<List<Headers>> GetAllHeadersAsync(int companyId)
        {
            return await WithConnectionAsync(async connection =>
            {
                const string headersSql = @"
                    SELECT *
                    FROM Headers
                    WHERE CompanyId = @CompanyId
                    ORDER BY CreatedAt DESC;";
                var headersList = (await connection.QueryAsync<Headers>(
                    headersSql, new { CompanyId = companyId })).ToList();

                if (headersList.Count > 0)
                {
                    var headerIds = headersList.Select(h => h.HeaderId).ToArray();
                    // Use EmployeeId in your batch SELECT
                    var userSql = @"SELECT HeaderId, EmployeeId FROM HeaderAllowedUsers WHERE HeaderId IN @HeaderIds;";
                    var userMaps = (await connection.QueryAsync<(int HeaderId, int EmployeeId)>(
                        userSql, new { HeaderIds = headerIds }))
                        .GroupBy(u => u.HeaderId)
                        .ToDictionary(g => g.Key, g => g.Select(u => u.EmployeeId).ToList());

                    foreach (var header in headersList)
                        header.AllowedToUserIds = userMaps.TryGetValue(header.HeaderId, out var users)
                            ? users : new List<int>();
                }

                return headersList;
            });
        }

        public async Task UpdateHeaderAsync(Headers header, List<int> allowedUserIds)
        {
            try
            {
                await WithConnectionAsync(async connection =>
                {
                    using var trx = connection.BeginTransaction();

                    // Update existing header
                    const string updateHeaderSql = @"
                UPDATE Headers
                SET HeaderName = @HeaderName,
                    MaxAllowedAmount = @MaxAllowedAmount,
                    Description = @Description
                WHERE HeaderId = @HeaderId AND CompanyId = @CompanyId;";
                    await connection.ExecuteAsync(updateHeaderSql, header, trx);

                    // Delete old allowed users
                    const string delSql = @"DELETE FROM HeaderAllowedUsers WHERE HeaderId = @HeaderId;";
                    await connection.ExecuteAsync(delSql, new { HeaderId = header.HeaderId }, trx);

                    // Get all valid employee IDs for this company
                    var validEmployeeIds = new HashSet<int>(
                        connection.Query<int>("SELECT Id FROM Employees WHERE CompanyId = @CompanyId", new { CompanyId = header.CompanyId }, trx)
                    );

                    // Insert new allowed users, but only valid EmployeeIds
                    const string insSql = @"INSERT INTO HeaderAllowedUsers (HeaderId, EmployeeId) VALUES (@HeaderId, @EmployeeId);";
                    foreach (var employeeId in allowedUserIds ?? new List<int>())
                    {
                        if (!validEmployeeIds.Contains(employeeId))
                            throw new Exception($"EmployeeId {employeeId} does not exist in Employees table for company {header.CompanyId}.");
                        await connection.ExecuteAsync(insSql, new { HeaderId = header.HeaderId, EmployeeId = employeeId }, trx);
                    }

                    trx.Commit();
                    return 0;
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateHeaderAsync] DB update error for HeaderId={header?.HeaderId}: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine("[InnerException] " + ex.InnerException.Message);
                throw new Exception($"Failed to update header (HeaderId={header?.HeaderId}): {ex.Message}", ex);
            }
        }
    }
}
