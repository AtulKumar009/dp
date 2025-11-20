using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using HIT.DAL.db;
using HIT.DAL.Interfaces.PF;
using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.PF
{
    public class PFTransactionRepository : BaseRepository, IPFTransactionRepository
    {

        public async Task<PFTransaction?> GetPFTransactionByIdAsync(int PFTransactionId, int companyId)
        {
            try {
                using var connection = DbContextHelper.GetConnection();
                String sql = @"
               SELECT * FROM PFTransaction Where PFTransactionId =@PFTransactionId AND  CompanyId = @CompanyId

                ";
                return await connection.QueryFirstOrDefaultAsync<PFTransaction>(sql, new { PFTransactionId = PFTransactionId, CompanyId = companyId });

            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] PfTansaction.GetPFTransactionByIdAsync failed" + ex.Message);
                throw;


            }
        }


        public async Task<List<PFTransaction>> GetAllPFTransactionsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @" SELECT * FROM PFTransaction  WHERE CompanyId = @CompanyId ";
                var result = await connection.QueryAsync<PFTransaction>(sql, new { CompanyId = companyId });

                return result.ToList();

            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] PfTansaction.GetAllPFTransactionsAsync failed" + ex.Message);
                throw;


            }
        }
        public async Task AddContributionsAsync(int transactionId, List<PFTransactionContribution> contributions)
        {
            using var connection = DbContextHelper.GetConnection();

            var query = @"INSERT INTO PFTransactionContribution
                  (PFTransactionId, AccountCode, EmployeeShare, EmployerShare, CreatedAt, CreatedBy)
                  VALUES (@PFTransactionId, @AccountCode, @EmployeeShare, @EmployerShare, @CreatedAt, @CreatedBy)";

            foreach (var c in contributions)
            {
                await connection.ExecuteAsync(query, new
                {
                    PFTransactionId = transactionId,
                    c.AccountCode,
                    c.EmployeeShare,
                    c.EmployerShare,
                    c.CreatedAt,
                    c.CreatedBy
                });
            }
        }


        public async Task<int> CreatePfTransactionAsync(PFTransaction transaction)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();

                // ✅ Check if employee exists
                var employeeExists = await conn.ExecuteScalarAsync<int>(
       "SELECT COUNT(1) FROM Employees WHERE Id = @Id",
       new { Id = transaction.EmployeeId } 
   );

                if (employeeExists == 0)
                    throw new InvalidOperationException($"Employee with Id {transaction.EmployeeId} does not exist in Employees table.");

                var parameters = new DynamicParameters();

                // Required fields
                parameters.Add("@EmployeeId", transaction.EmployeeId);
                parameters.Add("@CompanyId", transaction.CompanyId);
                parameters.Add("@PFSettingsId", transaction.PFSettingsId);
                parameters.Add("@PFEmployeeMappingId", transaction.PFEmployeeMappingId);

                // Payroll Context
                parameters.Add("@PayrollMonth", transaction.PayrollMonth);

                // Calculated Snapshot
                parameters.Add("@WageConsidered", transaction.WageConsidered);
                parameters.Add("@EmployeeContribution", transaction.EmployeeContribution);
                parameters.Add("@EmployerContribution", transaction.EmployerContribution);
                parameters.Add("@TotalContribution", transaction.TotalContribution);

                // Audit / Formula Trace
                parameters.Add("@FormulaUsed", transaction.FormulaUsed);

                // Workflow Status
                parameters.Add("@TransactionStatusId", transaction.TransactionStatusId);
                parameters.Add("@ProcessedAt", transaction.ProcessedAt);

                // Metadata
                parameters.Add("@CreatedAt", transaction.CreatedAt);
                parameters.Add("@CreatedBy", transaction.CreatedBy);
                parameters.Add("@UpdatedAt", transaction.UpdatedAt);
                parameters.Add("@UpdatedBy", transaction.UpdatedBy);

                var query = @"
            INSERT INTO PFTransaction (
                EmployeeId,
                CompanyId,
                PFSettingsId,
                PFEmployeeMappingId,
                PayrollMonth,
                WageConsidered,
                EmployeeContribution,
                EmployerContribution,
                TotalContribution,
                FormulaUsed,
                TransactionStatusId,
                ProcessedAt,
                CreatedAt,
                CreatedBy,
                UpdatedAt,
                UpdatedBy
            )
            VALUES (
                @EmployeeId,
                @CompanyId,
                @PFSettingsId,
                @PFEmployeeMappingId,
                @PayrollMonth,
                @WageConsidered,
                @EmployeeContribution,
                @EmployerContribution,
                @TotalContribution,
                @FormulaUsed,
                @TransactionStatusId,
                @ProcessedAt,
                @CreatedAt,
                @CreatedBy,
                @UpdatedAt,
                @UpdatedBy
            );
            SELECT CAST(SCOPE_IDENTITY() as int);";

                var newId = await conn.ExecuteScalarAsync<int>(query, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] PfTansaction.CreatePfTransactionAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<int> UpdatePFTransactionAsync(PFTransaction transaction)
        {
            using var conn = DbContextHelper.GetConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@PFTransactionId", transaction.PFTransactionId);
            parameters.Add("@EmployeeId", transaction.EmployeeId);
            parameters.Add("@CompanyId", transaction.CompanyId);
            parameters.Add("@PFSettingsId", transaction.PFSettingsId);
            parameters.Add("@PFEmployeeMappingId", transaction.PFEmployeeMappingId);
            parameters.Add("@PayrollMonth", transaction.PayrollMonth);
            parameters.Add("@WageConsidered", transaction.WageConsidered);
            parameters.Add("@EmployeeContribution", transaction.EmployeeContribution);
            parameters.Add("@EmployerContribution", transaction.EmployerContribution);
            parameters.Add("@TotalContribution", transaction.TotalContribution);
            parameters.Add("@FormulaUsed", transaction.FormulaUsed);
            parameters.Add("@TransactionStatusId", transaction.TransactionStatusId);
            parameters.Add("@ProcessedAt", transaction.ProcessedAt);
            parameters.Add("@UpdatedAt", transaction.UpdatedAt);
            parameters.Add("@UpdatedBy", transaction.UpdatedBy);

            var query = @"
        UPDATE PFTransaction
        SET
            EmployeeId = @EmployeeId,
            CompanyId = @CompanyId,
            PFSettingsId = @PFSettingsId,
            PFEmployeeMappingId = @PFEmployeeMappingId,
            PayrollMonth = @PayrollMonth,
            WageConsidered = @WageConsidered,
            EmployeeContribution = @EmployeeContribution,
            EmployerContribution = @EmployerContribution,
            TotalContribution = @TotalContribution,
            FormulaUsed = @FormulaUsed,
            TransactionStatusId = @TransactionStatusId,
            ProcessedAt = @ProcessedAt,
            UpdatedAt = @UpdatedAt,
            UpdatedBy = @UpdatedBy
        WHERE PFTransactionId = @PFTransactionId;";

            return await conn.ExecuteAsync(query, parameters);
        }

        public async Task<int> UpdatePFTransactionAsync1(PFTransaction transaction, List<string> changedFields)
        {
            if (changedFields == null || !changedFields.Any())
                return 0; // nothing to update

            using var conn = DbContextHelper.GetConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@PFTransactionId", transaction.PFTransactionId);

            var setClauses = new List<string>();

            if (changedFields.Contains("WageConsidered"))
            {
                setClauses.Add("WageConsidered = @WageConsidered");
                parameters.Add("@WageConsidered", transaction.WageConsidered);
            }

            if (changedFields.Contains("EmployeeContribution"))
            {
                setClauses.Add("EmployeeContribution = @EmployeeContribution");
                parameters.Add("@EmployeeContribution", transaction.EmployeeContribution);
            }

            if (changedFields.Contains("EmployerContribution"))
            {
                setClauses.Add("EmployerContribution = @EmployerContribution");
                parameters.Add("@EmployerContribution", transaction.EmployerContribution);
            }

            if (changedFields.Contains("TotalContribution"))
            {
                setClauses.Add("TotalContribution = @TotalContribution");
                parameters.Add("@TotalContribution", transaction.TotalContribution);
            }

            if (changedFields.Contains("FormulaUsed"))
            {
                setClauses.Add("FormulaUsed = @FormulaUsed");
                parameters.Add("@FormulaUsed", transaction.FormulaUsed);
            }

            if (changedFields.Contains("TransactionStatusId"))
            {
                setClauses.Add("TransactionStatusId = @TransactionStatusId");
                parameters.Add("@TransactionStatusId", transaction.TransactionStatusId);
            }

            if (changedFields.Contains("ProcessedAt"))
            {
                setClauses.Add("ProcessedAt = @ProcessedAt");
                parameters.Add("@ProcessedAt", transaction.ProcessedAt);
            }

            if (changedFields.Contains("UpdatedAt"))
            {
                setClauses.Add("UpdatedAt = @UpdatedAt");
                parameters.Add("@UpdatedAt", transaction.UpdatedAt);
            }

            if (changedFields.Contains("UpdatedBy"))
            {
                setClauses.Add("UpdatedBy = @UpdatedBy");
                parameters.Add("@UpdatedBy", transaction.UpdatedBy);
            }

            var query = $"UPDATE PFTransaction SET {string.Join(", ", setClauses)} WHERE PFTransactionId = @PFTransactionId;";
            return await conn.ExecuteAsync(query, parameters);
        }







        public async Task<List<PFTransactionContribution>> GetContributionsByTransactionIdAsync(int transactionId)
        {
            using var connection = DbContextHelper.GetConnection();
            var query = @"SELECT * 
                  FROM PFTransactionContribution
                  WHERE PFTransactionId = @TransactionId";

            var result = await connection.QueryAsync<PFTransactionContribution>(query, new { TransactionId = transactionId });
            return result.ToList();
        }

    }
}
