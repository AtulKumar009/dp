using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ESI;
using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ESI
{
    public class ESIContributionTransactionRepository :BaseRepository , IESIContributionTransactionRepository
    {
        
       public async Task<List<GetESIContributionTransaction>> GetAllESIContributionTransactionsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
            SELECT 
                t.ContributionId,
                t.CompanyId,
                t.EmployeeId,
                t.RuleId,
                t.Month,
                t.Year,
                t.PayDays,
                t.ESIWages,
                t.EmployeeContribution,
                t.EmployerContribution,
                t.TotalContribution,
                t.CreatedBy,
                t.CreatedAt,
                e.FullName AS EmployeeName,
                ed.ESINumber
            FROM ESIContributionTransaction t
            INNER JOIN Employees e ON t.EmployeeId = e.Id
            LEFT JOIN ESI_EmployeeDetails ed 
                ON t.EmployeeId = ed.EmployeeId 
                AND t.CompanyId = ed.CompanyId
            WHERE t.CompanyId = @CompanyId
        ";

                var result = await connection.QueryAsync<GetESIContributionTransaction>(
                    sql,
                    new { CompanyId = companyId }
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to fetch ESI Contribution Transactions: {ex.Message}");
                throw;
            }
        }

        public async Task<ESIContributionTransaction?> GetESIContributionTransactionByIdAsync(int contributionId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
                    SELECT * 
                    FROM ESIContributionTransaction 
                    WHERE ContributionId = @ContributionId AND CompanyId = @CompanyId
                ";

                return await connection.QueryFirstOrDefaultAsync<ESIContributionTransaction>(
                    sql,
                    new { ContributionId = contributionId, CompanyId = companyId }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetESIContributionTransactionByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreateESIContributionTransactionAsync(ESIContributionTransaction transaction)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", transaction.CompanyId);
                parameters.Add("@EmployeeId", transaction.EmployeeId);
                parameters.Add("@RuleId", transaction.RuleId);
                parameters.Add("@Month", transaction.Month);
                parameters.Add("@Year", transaction.Year);
                parameters.Add("@PayDays", transaction.PayDays);
                parameters.Add("@ESIWages", transaction.ESIWages);
                parameters.Add("@EmployeeContribution", transaction.EmployeeContribution);
                parameters.Add("@EmployerContribution", transaction.EmployerContribution);
                parameters.Add("@TotalContribution", transaction.TotalContribution);
                parameters.Add("@CreatedBy", transaction.CreatedBy);
                parameters.Add("@CreatedAt", transaction.CreatedAt);

                string sql = @"
            INSERT INTO ESIContributionTransaction
                (CompanyId, EmployeeId, RuleId, Month, Year, PayDays, ESIWages,
                 EmployeeContribution, EmployerContribution, TotalContribution,
                 CreatedBy, CreatedAt)
            VALUES
                (@CompanyId, @EmployeeId, @RuleId, @Month, @Year, @PayDays, @ESIWages,
                 @EmployeeContribution, @EmployerContribution, @TotalContribution,
                 @CreatedBy, @CreatedAt);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

                var newId = await connection.ExecuteScalarAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CreateESIContributionTransactionAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> UpdateESIContributionTransactionAsync(ESIContributionTransaction transaction)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@ContributionId", transaction.ContributionId);
                parameters.Add("@CompanyId", transaction.CompanyId);
                parameters.Add("@EmployeeId", transaction.EmployeeId);
                parameters.Add("@RuleId", transaction.RuleId);
                parameters.Add("@Month", transaction.Month);
                parameters.Add("@Year", transaction.Year);
                parameters.Add("@PayDays", transaction.PayDays);
                parameters.Add("@ESIWages", transaction.ESIWages);
                parameters.Add("@EmployeeContribution", transaction.EmployeeContribution);
                parameters.Add("@EmployerContribution", transaction.EmployerContribution);
                parameters.Add("@TotalContribution", transaction.TotalContribution);
                parameters.Add("@UpdatedBy", transaction.UpdatedBy);
                parameters.Add("@UpdatedAt", transaction.UpdatedAt);

                string sql = @"
            UPDATE ESIContributionTransaction
            SET EmployeeId = @EmployeeId,
                RuleId = @RuleId,
                Month = @Month,
                Year = @Year,
                PayDays = @PayDays,
                ESIWages = @ESIWages,
                EmployeeContribution = @EmployeeContribution,
                EmployerContribution = @EmployerContribution,
                TotalContribution = @TotalContribution,
                UpdatedBy = @UpdatedBy,
                UpdatedAt = @UpdatedAt
            WHERE ContributionId = @ContributionId AND CompanyId = @CompanyId;
        ";

                var rowsAffected = await connection.ExecuteAsync(sql, parameters);
                return rowsAffected; // returns 1 if updated, 0 if not found
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateESIContributionTransactionAsync failed: {ex.Message}");
                throw;
            }
        }
        public async Task<List<ESIContributionReportModel>> GetESIContributionReportAsync(int companyId, int month, int year)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
            SELECT 
                t.ContributionId,
                t.CompanyId,
                t.EmployeeId,
                t.RuleId,
                t.Month,
                t.Year,
                t.PayDays,
                t.ESIWages,
                t.EmployeeContribution,
                t.EmployerContribution,
                t.TotalContribution,
                t.CreatedBy,
                t.CreatedAt,
                e.FullName AS EmployeeName,
                d.Name AS Department,
                e.EmployeeCode AS PayCode,
                e.EmployeeCode AS ESINumber,   -- if ESINumber is stored somewhere else, adjust
                '' AS Contractor
            FROM ESIContributionTransaction t
            INNER JOIN Employees e ON t.EmployeeId = e.Id
            LEFT JOIN Departments d ON e.DepartmentId = d.Id
            WHERE t.CompanyId = @CompanyId AND t.Month = @Month AND t.Year = @Year
            ORDER BY e.FullName
        ";

                var result = await connection.QueryAsync<ESIContributionReportModel>(
                    sql,
                    new { CompanyId = companyId, Month = month, Year = year }
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetESIContributionReportAsync failed: {ex.Message}");
                throw;
            }
        }

    }
}
