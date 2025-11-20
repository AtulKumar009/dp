using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Models.SalaryCalculation;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.SalaryCalculation
{
    public class CalculatedSalaryRepository : BaseRepository, ICalculatedSalaryRepository
    {
        private readonly ILogger<CalculatedSalaryRepository> _logger;

        public CalculatedSalaryRepository(ILogger<CalculatedSalaryRepository> logger)
        {
            _logger = logger;
        }

        public async Task<int> UpdateOTSummaryAsync(
    int calculatedSalaryId,
    decimal overtimeHours,
    decimal overtimeAmount,
    decimal specialAllowance,
    int updatedBy)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
            UPDATE CalculatedSalary
            SET 
                OvertimeHours = @OvertimeHours,
                OvertimeAmount = @OvertimeAmount,
                SpecialAllowance = @SpecialAllowance,
                UpdatedAt = @UpdatedAt,
                UpdatedBy = @UpdatedBy
            WHERE CalculatedSalaryId = @CalculatedSalaryId
        ";

                return await conn.ExecuteAsync(sql, new
                {
                    CalculatedSalaryId = calculatedSalaryId,
                    OvertimeHours = overtimeHours,
                    OvertimeAmount = overtimeAmount,
                    SpecialAllowance = specialAllowance,
                    UpdatedAt = DateTime.UtcNow,
                    UpdatedBy = updatedBy
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating OT Summary. SalaryId={SalaryId}",
                    calculatedSalaryId);
                throw;
            }
        }
        public async Task<List<CalculatedSalary>> GetCalculatedSalaryByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM CalculatedSalary WHERE EmployeeId = @employeeId AND CompanyId = @companyId";
                var result = await conn.QueryAsync<CalculatedSalary>(sql, new { employeeId, companyId });

                _logger.LogInformation("Fetched {Count} CalculatedSalary records for EmployeeId: {EmployeeId}", result.Count(), employeeId);
                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching CalculatedSalary by EmployeeId: {EmployeeId}", employeeId);
                throw;
            }
        }
        public async Task<bool> ExistsByEmployeeAndDateAsync(int employeeId, DateTime date, int companyId)
        {
            using var conn = CreateConnection();
            var sql = @"SELECT COUNT(1) FROM CalculatedSalary
                WHERE EmployeeId = @EmployeeId 
                  AND CompanyId = @CompanyId
                  AND Month = @Month
                  AND Year = @Year";
            int count = await conn.ExecuteScalarAsync<int>(sql, new
            {
                EmployeeId = employeeId,
                CompanyId = companyId,
                Month = date.Month,
                Year = date.Year
            });
            return count > 0;
        }
        public async Task<int> UpdatePFEmployeeAsync(int calculatedSalaryId, decimal pfEmployee, decimal totalDeductions, decimal netSalary, int updatedBy)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
          UPDATE CalculatedSalary
          SET PFEmployee = @PFEmployee,
              TotalDeductions = @TotalDeductions,
              NetSalary = @NetSalary,
              UpdatedAt = @UpdatedAt,
              UpdatedBy = @UpdatedBy
          WHERE CalculatedSalaryId = @CalculatedSalaryId";
                return await conn.ExecuteAsync(sql, new
                {
                    PFEmployee = pfEmployee,
                    TotalDeductions = totalDeductions,
                    NetSalary = netSalary,
                    UpdatedAt = DateTime.UtcNow,
                    UpdatedBy = updatedBy,
                    CalculatedSalaryId = calculatedSalaryId
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdatePFEmployeeAsync] ERROR for CalculatedSalaryId={calculatedSalaryId}: {ex.Message}");
                throw new Exception($"Failed to update PFEmployee for CalculatedSalaryId={calculatedSalaryId}: {ex.Message}", ex);
            }
        }

        public async Task<CalculatedSalary?> CreateCalculatedSalaryAsync(CalculatedSalary salary)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
                    INSERT INTO CalculatedSalary
                    (
                        EmployeeId, EmployeeCode, EmployeeName,
                        Month, Year, AbsentDays, TotalWorkingDays,
                        BasicSalary, HRA, ConveyanceAllowance, FixedAllowance, Bonus, Arrears,
                        OvertimeHours, OvertimeRate, OvertimeAmount, LeaveEncashment, SpecialAllowance,
                        PFEmployee, ESICEmployee, ProfessionalTax, TDS, LoanRepayment, OtherDeductions,
                        GrossEarnings, TotalDeductions, NetSalary, CTC,
                        StatusId, CreatedAt, CreatedBy ,CompanyId
                    )
                    VALUES
                    (
                        @EmployeeId, @EmployeeCode, @EmployeeName,
                        @Month, @Year, @AbsentDays, @TotalWorkingDays,
                        @BasicSalary, @HRA, @ConveyanceAllowance, @FixedAllowance, @Bonus, @Arrears,
                        @OvertimeHours, @OvertimeRate, @OvertimeAmount, @LeaveEncashment, @SpecialAllowance,
                        @PFEmployee, @ESICEmployee, @ProfessionalTax, @TDS, @LoanRepayment, @OtherDeductions,
                        @GrossEarnings, @TotalDeductions, @NetSalary, @CTC,
                        @StatusId, @CreatedAt, @CreatedBy ,@CompanyId
                    );
                    SELECT CAST(SCOPE_IDENTITY() as int);
                ";

                var newId = await conn.ExecuteScalarAsync<int>(sql, salary);
                salary.CalculatedSalaryId = newId;

                _logger.LogInformation("Created CalculatedSalary record successfully. EmployeeId: {EmployeeId}, SalaryId: {SalaryId}", salary.EmployeeId, newId);

                return salary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating CalculatedSalary for EmployeeId: {EmployeeId}", salary.EmployeeId);
                throw;
            }
        }

        public async Task<int> UpdateCalculatedSalaryAsync(CalculatedSalary salary)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE CalculatedSalary
                    SET
                        EmployeeCode = @EmployeeCode,
                        EmployeeName = @EmployeeName,
                        Month = @Month,
                        Year = @Year,
                        AbsentDays = @AbsentDays,
                        TotalWorkingDays = @TotalWorkingDays,
                        BasicSalary = @BasicSalary,
                        HRA = @HRA,
                        ConveyanceAllowance = @ConveyanceAllowance,
                        FixedAllowance = @FixedAllowance,
                        Bonus = @Bonus,
                        Arrears = @Arrears,
                        OvertimeHours = @OvertimeHours,
                        OvertimeRate = @OvertimeRate,
                        OvertimeAmount = @OvertimeAmount,
                        LeaveEncashment = @LeaveEncashment,
                        SpecialAllowance = @SpecialAllowance,
                        PFEmployee = @PFEmployee,
                        ESICEmployee = @ESICEmployee,
                        ProfessionalTax = @ProfessionalTax,
                        TDS = @TDS,
                        LoanRepayment = @LoanRepayment,
                        OtherDeductions = @OtherDeductions,
                        GrossEarnings = @GrossEarnings,
                        TotalDeductions = @TotalDeductions,
                        NetSalary = @NetSalary,
                        CTC = @CTC,
                        StatusId = @StatusId,
                        UpdatedAt = @UpdatedAt,
                        UpdatedBy = @UpdatedBy
                    WHERE CalculatedSalaryId = @CalculatedSalaryId
                ";

                var rows = await conn.ExecuteAsync(sql, salary);
                _logger.LogInformation("Updated CalculatedSalary successfully. SalaryId: {SalaryId}, RowsAffected: {Rows}", salary.CalculatedSalaryId, rows);
                return rows;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating CalculatedSalary. SalaryId: {SalaryId}", salary.CalculatedSalaryId);
                throw;
            }
        }

        public async Task<CalculatedSalary?> GetCalculatedSalaryByIdAsync(int salaryId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM CalculatedSalary WHERE CalculatedSalaryId = @salaryId AND CompanyId = @companyId";
                var result = await conn.QueryFirstOrDefaultAsync<CalculatedSalary>(sql, new { salaryId, companyId });

                if (result == null)
                    _logger.LogWarning("No CalculatedSalary found for SalaryId: {SalaryId}, CompanyId: {CompanyId}", salaryId, companyId);
                else
                    _logger.LogInformation("Fetched CalculatedSalary successfully. SalaryId: {SalaryId}, CompanyId: {CompanyId}", salaryId, companyId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching CalculatedSalary by ID: {SalaryId}", salaryId);
                throw;
            }
        }

        public async Task<List<CalculatedSalary>> GetAllCalculatedSalariesAsync(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM CalculatedSalary WHERE CompanyId = @companyId";
                var result = await conn.QueryAsync<CalculatedSalary>(sql, new { companyId });

                _logger.LogInformation("Fetched {Count} CalculatedSalary records for CompanyId: {CompanyId}", result.Count(), companyId);
                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all CalculatedSalary records for CompanyId: {CompanyId}", companyId);
                throw;
            }
        }
        public async Task<CalculatedSalary?> GetByEmployeeMonthYearAsync(int employeeId, int month, int year, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"SELECT * FROM CalculatedSalary 
                    WHERE EmployeeId = @employeeId AND Month = @month AND Year = @year AND CompanyId = @companyId";
                var result = await conn.QueryFirstOrDefaultAsync<CalculatedSalary>(sql, new { employeeId, month, year, companyId });

                if (result == null)
                    _logger.LogInformation("No CalculatedSalary found for EmployeeId={EmployeeId}, Month={Month}, Year={Year}, CompanyId={CompanyId}", employeeId, month, year, companyId);
                else
                    _logger.LogInformation("Fetched CalculatedSalary for EmployeeId={EmployeeId}, Month={Month}, Year={Year}, CompanyId={CompanyId}", employeeId, month, year, companyId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching CalculatedSalary by employee/month/year.");
                throw;
            }
        }
        public async Task<int> UpdateESICEmployeeAsync(int calculatedSalaryId, decimal newESICEmployee, int updatedBy)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
            UPDATE CalculatedSalary
            SET
                ESICEmployee = @newESICEmployee,
                UpdatedAt = @UpdatedAt,
                UpdatedBy = @UpdatedBy
            WHERE CalculatedSalaryId = @calculatedSalaryId
        ";

                var parameters = new
                {
                    calculatedSalaryId,
                    newESICEmployee,
                    UpdatedAt = DateTime.UtcNow,
                    UpdatedBy = updatedBy
                };

                var rows = await conn.ExecuteAsync(sql, parameters);
                _logger.LogInformation("Updated ESICEmployee for SalaryId: {SalaryId}, NewESIC: {ESIC}, RowsAffected: {Rows}", calculatedSalaryId, newESICEmployee, rows);
                return rows;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating ESICEmployee for SalaryId: {SalaryId}", calculatedSalaryId);
                throw;
            }
        }
        public async Task<int> BulkInsertOrUpdateAsync(IEnumerable<CalculatedSalary> salaries)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var affectedRows = 0;

                foreach (var salary in salaries)
                {
                    var existing = await conn.QueryFirstOrDefaultAsync<CalculatedSalary>(
                        "SELECT CalculatedSalaryId FROM CalculatedSalary WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year",
                        new { salary.EmployeeId, salary.Month, salary.Year });

                    if (existing == null)
                    {
                        await CreateCalculatedSalaryAsync(salary);
                    }
                    else
                    {
                        affectedRows += await UpdateCalculatedSalaryAsync(salary);
                    }
                }

                _logger.LogInformation("Bulk insert/update of CalculatedSalary completed. Total affected: {Rows}", affectedRows);
                return affectedRows;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during bulk insert/update of CalculatedSalary records");
                throw;
            }
        }
    }
}
