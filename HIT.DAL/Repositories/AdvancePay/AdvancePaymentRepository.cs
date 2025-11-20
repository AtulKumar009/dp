 using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.AdvancePay;
using HIT.DAL.Models.AdvancePay;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.AdvancePay
{
    public class AdvancePaymentRepository : BaseRepository, IAdvancePaymentRepository
    {
        // ----------------- AdvancePayment -----------------
        public async Task<int> CreateAsync(AdvancePayment advancePayment)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", advancePayment.EmployeeId);
                parameters.Add("@CompanyId", advancePayment.CompanyId);
                parameters.Add("@AdvancePaymentAmount", advancePayment.AdvancePaymentAmount);
                parameters.Add("@AdvancePaymentType", advancePayment.AdvancePaymentType);
                parameters.Add("@NoOfInstallments", advancePayment.NoOfInstallments);
                parameters.Add("@InstallmentAmount", advancePayment.InstallmentAmount);
                parameters.Add("@RepaymentStartDate", advancePayment.RepaymentStartDate);
                parameters.Add("@BalanceAmount", advancePayment.BalanceAmount);
                parameters.Add("@StatusId", advancePayment.StatusId);
                parameters.Add("@SubmittedBy", advancePayment.SubmittedBy);
                parameters.Add("@CreatedOn", advancePayment.CreatedOn);
                parameters.Add("@IsActive", advancePayment.IsActive);
                parameters.Add("@Reason", advancePayment.Reason);
                parameters.Add("@Comments", advancePayment.Comments);

                string sql = @"
                   INSERT INTO AdvancePayment
(EmployeeId, CompanyId, AdvancePaymentAmount, AdvancePaymentType, NoOfInstallments, InstallmentAmount, RepaymentStartDate,
 BalanceAmount, StatusId, Reason, Comments, SubmittedBy, CreatedOn, IsActive)
OUTPUT INSERTED.AdvancePaymentId
VALUES
(@EmployeeId, @CompanyId, @AdvancePaymentAmount, @AdvancePaymentType, @NoOfInstallments, @InstallmentAmount, @RepaymentStartDate,
 @BalanceAmount, @StatusId, @Reason, @Comments, @SubmittedBy, @CreatedOn, @IsActive);
                ";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.CreateAsync failed: " + ex.Message);
                throw;
            }
        }
        // In AdvancePaymentRepository.cs
        public async Task UpdateEmployeeSalaryLoanRepaymentAsync(int employeeId, int companyId, int month, int year, decimal loanAmount)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                const string sql = @"
            UPDATE CalculatedSalary 
            SET LoanRepayment = @LoanAmount,
                TotalDeductions = TotalDeductions - ISNULL(LoanRepayment, 0) + @LoanAmount,
                NetSalary = GrossEarnings - (TotalDeductions - ISNULL(LoanRepayment, 0) + @LoanAmount),
                UpdatedAt = GETUTCDATE()
            WHERE EmployeeId = @EmployeeId 
              AND CompanyId = @CompanyId
              AND Month = @Month 
              AND Year = @Year";

                var rowsAffected = await connection.ExecuteAsync(sql, new
                {
                    EmployeeId = employeeId,
                    CompanyId = companyId,
                    Month = month,
                    Year = year,
                    LoanAmount = loanAmount
                });

                Console.WriteLine($"[INFO] ✅ Updated LoanRepayment in CalculatedSalary: EmployeeId={employeeId}, Month={month}/{year}, Amount=₹{loanAmount:N2}, Rows={rowsAffected}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateEmployeeSalaryLoanRepaymentAsync failed: {ex.Message}");
                throw;
            }
        }

        
        public async Task UpdateAdvancePaymentStatusAsync(int advancePaymentId, int statusId)
        {
            try
            {
                Console.WriteLine($"[INFO] UpdateAdvancePaymentStatusAsync called for AdvancePaymentId={advancePaymentId}, StatusId={statusId}");

                using var connection = DbContextHelper.GetConnection();
                const string sql = @"
            UPDATE AdvancePayment 
            SET StatusId = @StatusId,
                UpdatedOn = GETUTCDATE()
            WHERE AdvancePaymentId = @AdvancePaymentId";

                var rowsAffected = await connection.ExecuteAsync(sql, new
                {
                    AdvancePaymentId = advancePaymentId,
                    StatusId = statusId
                });

                if (rowsAffected == 0)
                {
                    Console.WriteLine($"[WARNING] No rows updated for AdvancePaymentId={advancePaymentId}. Record may not exist.");
                }
                else
                {
                    Console.WriteLine($"[INFO] ✅ UpdateAdvancePaymentStatusAsync: Updated {rowsAffected} row(s) for AdvancePaymentId={advancePaymentId}, StatusId={statusId}");
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[ERROR] ❌ SQL Error in UpdateAdvancePaymentStatusAsync for AdvancePaymentId={advancePaymentId}");
                Console.WriteLine($"[ERROR] SQL Error Number: {sqlEx.Number}");
                Console.WriteLine($"[ERROR] SQL Error Message: {sqlEx.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {sqlEx.StackTrace}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ❌ UpdateAdvancePaymentStatusAsync failed for AdvancePaymentId={advancePaymentId}");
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
        public async Task<AdvancePayment?> GetByIdAsync(int advancePaymentId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "SELECT * FROM AdvancePayment WHERE AdvancePaymentId = @Id AND IsActive = 1";
                return await connection.QueryFirstOrDefaultAsync<AdvancePayment>(sql, new { Id = advancePaymentId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.GetByIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<List<AdvancePayment>> GetAllByEmployeeAsync(int employeeId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "SELECT * FROM AdvancePayment WHERE EmployeeId = @EmployeeId AND IsActive = 1";
                var result = await connection.QueryAsync<AdvancePayment>(sql, new { EmployeeId = employeeId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.GetAllByEmployeeAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task UpdateAsync(AdvancePayment advancePayment)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    UPDATE AdvancePayment SET
                        AdvancePaymentAmount = @AdvancePaymentAmount,
                        AdvancePaymentType = @AdvancePaymentType,
                        NoOfInstallments = @NoOfInstallments,
                        InstallmentAmount = @InstallmentAmount,
                        RepaymentStartDate = @RepaymentStartDate,
                        RepaymentEndDate = @RepaymentEndDate,
                        AmountRepaid = @AmountRepaid,
                        BalanceAmount = @BalanceAmount,
                        IsFullyRepaid = @IsFullyRepaid,
                        StatusId = @StatusId,
                        Reason = @Reason,
                        Comments = @Comments,
                        ApprovedBy = @ApprovedBy,
                        UpdatedOn = @UpdatedOn,
                        IsActive = @IsActive
                    WHERE AdvancePaymentId = @AdvancePaymentId";
                await connection.ExecuteAsync(sql, advancePayment);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.UpdateAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task DeleteAsync(int advancePaymentId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "UPDATE AdvancePayment SET IsActive = 0, UpdatedOn = GETUTCDATE() WHERE AdvancePaymentId = @Id";
                await connection.ExecuteAsync(sql, new { Id = advancePaymentId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.DeleteAsync failed: " + ex.Message);
                throw;
            }
        }

        // ----------------- AdvancePaymentInstallment -----------------
        public async Task CreateInstallmentsAsync(List<AdvancePaymentInstallment> installments)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    INSERT INTO AdvancePaymentInstallment
                    (AdvancePaymentId, InstallmentNumber, InstallmentAmount, DueDate, StatusId, CreatedOn, IsActive)
                    VALUES
                    (@AdvancePaymentId, @InstallmentNumber, @InstallmentAmount, @DueDate, @StatusId, @CreatedOn, @IsActive);";

                await connection.ExecuteAsync(sql, installments);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.CreateInstallmentsAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<List<AdvancePaymentInstallment>> GetInstallmentsByPaymentIdAsync(int advancePaymentId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "SELECT * FROM AdvancePaymentInstallment WHERE AdvancePaymentId = @Id AND IsActive = 1 ORDER BY InstallmentNumber";
                var result = await connection.QueryAsync<AdvancePaymentInstallment>(sql, new { Id = advancePaymentId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.GetInstallmentsByPaymentIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task UpdateInstallmentAsync(AdvancePaymentInstallment installment)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    UPDATE AdvancePaymentInstallment SET
                        PaidDate = @PaidDate,
                        PaidAmount = @PaidAmount,
                        StatusId = @StatusId,
                        Comments = @Comments,
                        UpdatedOn = @UpdatedOn,
                        IsActive = @IsActive
                    WHERE InstallmentId = @InstallmentId";
                await connection.ExecuteAsync(sql, installment);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.UpdateInstallmentAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task DeleteInstallmentsByPaymentIdAsync(int advancePaymentId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "UPDATE AdvancePaymentInstallment SET IsActive = 0, UpdatedOn = GETUTCDATE() WHERE AdvancePaymentId = @Id";
                await connection.ExecuteAsync(sql, new { Id = advancePaymentId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.DeleteInstallmentsByPaymentIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<int>> GetApproversByAdvancePaymentIdAsync(int advancePaymentId)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"
        SELECT am.ApproverId
        FROM ApprovalMaster am
        INNER JOIN GenericRequestMaster gm ON gm.GenericRequestId = am.GenericRequestId
        INNER JOIN AdvancePayment ap ON ap.AdvancePaymentId = gm.ReferenceId -- OR via creation metadata if ReferenceId is null
        WHERE ap.AdvancePaymentId = @AdvancePaymentId
          AND am.IsActive = 1
    ";

            // If ReferenceId is NULL, use CreatedOn + EmployeeId + CompanyId to map instead:
            var sqlAlt = @"
        SELECT am.ApproverId
        FROM ApprovalMaster am
        INNER JOIN GenericRequestMaster gm ON gm.GenericRequestId = am.GenericRequestId
        INNER JOIN AdvancePayment ap 
            ON ap.EmployeeId = gm.EmployeeId 
           AND ap.CompanyId = gm.CompanyId
           AND CAST(ap.CreatedOn AS DATE) = CAST(gm.CreatedOn AS DATE)
        WHERE ap.AdvancePaymentId = @AdvancePaymentId
          AND am.IsActive = 1
    ";

            return await connection.QueryAsync<int>(sqlAlt, new { AdvancePaymentId = advancePaymentId });
        }
        public async Task<List<AdvancePayment>> GetAllByEmployeeAsync(int employeeId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"SELECT * 
                       FROM AdvancePayment 
                       WHERE EmployeeId = @EmployeeId 
                         AND CompanyId = @CompanyId
                         AND IsActive = 1";
                var result = await connection.QueryAsync<AdvancePayment>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] AdvancePaymentRepository.GetAllByEmployeeAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<AdvancePaymentInstallment?> GetInstallmentByIdAsync(int installmentId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
            SELECT * 
            FROM AdvancePaymentInstallment 
            WHERE InstallmentId = @InstallmentId AND IsActive = 1";

                return await connection.QueryFirstOrDefaultAsync<AdvancePaymentInstallment>(
                    sql,
                    new { InstallmentId = installmentId }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetInstallmentByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateAdvancePaymentBalanceAsync(int advancePaymentId, decimal amountRepaid, decimal balanceAmount, bool isFullyRepaid)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
            UPDATE AdvancePayment 
            SET AmountRepaid = @AmountRepaid,
                BalanceAmount = @BalanceAmount,
                IsFullyRepaid = @IsFullyRepaid,
                RepaymentEndDate = CASE WHEN @IsFullyRepaid = 1 THEN GETUTCDATE() ELSE RepaymentEndDate END,
                UpdatedOn = GETUTCDATE()
            WHERE AdvancePaymentId = @AdvancePaymentId";

                await connection.ExecuteAsync(sql, new
                {
                    AdvancePaymentId = advancePaymentId,
                    AmountRepaid = amountRepaid,
                    BalanceAmount = balanceAmount,
                    IsFullyRepaid = isFullyRepaid
                });

                Console.WriteLine($"[INFO] ✅ Updated AdvancePayment balance: AdvancePaymentId={advancePaymentId}, Repaid=₹{amountRepaid}, Balance=₹{balanceAmount}, FullyRepaid={isFullyRepaid}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateAdvancePaymentBalanceAsync failed: {ex.Message}");
                throw;
            }
        }
        public async Task MarkAdvanceAsActiveAsync(int advancePaymentId)
        {
            using var connection = DbContextHelper.GetConnection();
            await connection.ExecuteAsync(
                "UPDATE AdvancePayments SET IsActive = 1 WHERE AdvancePaymentId = @advancePaymentId",
                new { advancePaymentId }
            );
        }
        public async Task<List<AdvancePayment>> GetPendingAdvancesByEmployeeAsync(int employeeId, int companyId, DateTime payrollDate)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
            SELECT * 
            FROM AdvancePayment 
            WHERE EmployeeId = @EmployeeId 
              AND CompanyId = @CompanyId
              AND IsActive = 1
              AND IsFullyRepaid = 0
              AND RepaymentMode = 'SalaryDeduction'
              AND RepaymentStartDate <= @PayrollDate
            ORDER BY CreatedOn";

                var result = await connection.QueryAsync<AdvancePayment>(sql, new
                {
                    EmployeeId = employeeId,
                    CompanyId = companyId,
                    PayrollDate = payrollDate
                });

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetPendingAdvancesByEmployeeAsync failed: {ex.Message}");
                throw;
            }
        }

    }
}
