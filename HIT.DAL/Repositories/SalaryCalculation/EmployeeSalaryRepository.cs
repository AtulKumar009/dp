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
    public class EmployeeSalaryRepository : BaseRepository, IEmployeeSalaryRepository
    {
        private readonly ILogger<EmployeeSalaryRepository> _logger;

        public EmployeeSalaryRepository(ILogger<EmployeeSalaryRepository> logger)
        {
            _logger = logger;
        }

        public async Task<EmployeeSalaryEntity?> CreateEmployeeSalaryAsync(EmployeeSalaryEntity salary)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
                    INSERT INTO EmployeeSalary
                    (
                        EmployeeId, EmployeeCode, EmployeeName,
                        BasicSalary, HRA, ConveyanceAllowance, FixedAllowance, Bonus, Arrears,
                        OvertimeRate, LeaveEncashment, SpecialAllowance,
                        PFEmployee, ESICEmployee, ProfessionalTax, TDS, LoanRepayment, OtherDeductions,
                        GrossEarnings, TotalDeductions, NetSalary, CTC,
                        CreatedAt, CreatedBy, CompanyId
                    )
                    VALUES
                    (
                        @EmployeeId, @EmployeeCode, @EmployeeName,
                        @BasicSalary, @HRA, @ConveyanceAllowance, @FixedAllowance, @Bonus, @Arrears,
                        @OvertimeRate, @LeaveEncashment, @SpecialAllowance,
                        @PFEmployee, @ESICEmployee, @ProfessionalTax, @TDS, @LoanRepayment, @OtherDeductions,
                        @GrossEarnings, @TotalDeductions, @NetSalary, @CTC,
                        @CreatedAt, @CreatedBy, @CompanyId
                    );
                    SELECT CAST(SCOPE_IDENTITY() as int);
                ";

                var newId = await conn.ExecuteScalarAsync<int>(sql, salary);
                salary.EmployeeSalaryEntityID = newId;

                _logger.LogInformation("Created EmployeeSalary record successfully. EmployeeId: {EmployeeId}, SalaryId: {SalaryId}", salary.EmployeeId, newId);

                return salary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating EmployeeSalary for EmployeeId: {EmployeeId}", salary.EmployeeId);
                throw; // Rethrow for upper layer handling
            }
        }

        public async Task<int> UpdateEmployeeSalaryAsync(EmployeeSalaryEntity salary)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE EmployeeSalary
                    SET
                        EmployeeCode = @EmployeeCode,
                        EmployeeName = @EmployeeName,
                        BasicSalary = @BasicSalary,
                        HRA = @HRA,
                        ConveyanceAllowance = @ConveyanceAllowance,
                        FixedAllowance = @FixedAllowance,
                        Bonus = @Bonus,
                        Arrears = @Arrears,
                        OvertimeRate = @OvertimeRate,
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
                        UpdatedAt = @UpdatedAt,
                        UpdatedBy = @UpdatedBy
                    WHERE EmployeeSalaryEntityID = @EmployeeSalaryEntityID
                      AND CompanyId = @CompanyId
                ";

                var rows = await conn.ExecuteAsync(sql, salary);
                _logger.LogInformation("Updated EmployeeSalary successfully. SalaryId: {SalaryId}, RowsAffected: {Rows}", salary.EmployeeSalaryEntityID, rows);
                return rows;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating EmployeeSalary. SalaryId: {SalaryId}", salary.EmployeeSalaryEntityID);
                throw;
            }
        }

        public async Task<EmployeeSalaryEntity?> GetSalaryByEmployeeId(int employeeId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
            SELECT *
            FROM EmployeeSalary
            WHERE EmployeeId = @employeeId
              AND CompanyId = @companyId
        ";
                var result = await conn.QueryFirstOrDefaultAsync<EmployeeSalaryEntity>(sql, new { employeeId, companyId });

                if (result == null)
                    _logger.LogWarning("No EmployeeSalary found for EmployeeId: {EmployeeId}, CompanyId: {CompanyId}", employeeId, companyId);
                else
                    _logger.LogInformation("Fetched EmployeeSalary successfully for EmployeeId: {EmployeeId}", employeeId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching EmployeeSalary for EmployeeId: {EmployeeId}", employeeId);
                throw;
            }
        }

        public async Task<EmployeeSalaryEntity?> GetEmployeeSalaryByIdAsync(int salaryId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
                    SELECT *
                    FROM EmployeeSalary
                    WHERE EmployeeSalaryEntityID = @salaryId
                      AND CompanyId = @companyId
                ";
                var result = await conn.QueryFirstOrDefaultAsync<EmployeeSalaryEntity>(sql, new { salaryId, companyId });

                if (result == null)
                    _logger.LogWarning("No EmployeeSalary found for SalaryId: {SalaryId}, CompanyId: {CompanyId}", salaryId, companyId);
                else
                    _logger.LogInformation("Fetched EmployeeSalary successfully. SalaryId: {SalaryId}", salaryId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching EmployeeSalary by ID: {SalaryId}", salaryId);
                throw;
            }
        }

        public async Task<List<EmployeeSalaryEntity>> GetAllEmployeeSalariesAsync(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM EmployeeSalary WHERE CompanyId = @companyId";
                var result = await conn.QueryAsync<EmployeeSalaryEntity>(sql, new { companyId });

                _logger.LogInformation("Fetched {Count} salary records for CompanyId: {CompanyId}", result.Count(), companyId);
                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all EmployeeSalary records for CompanyId: {CompanyId}", companyId);
                throw;
            }
        }
        public async Task<int> UpdateSalaryByEmployeeIdAsync(EmployeeSalaryEntity salary)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
            UPDATE EmployeeSalary
            SET
                EmployeeCode = @EmployeeCode,
                EmployeeName = @EmployeeName,
                BasicSalary = @BasicSalary,
                HRA = @HRA,
                ConveyanceAllowance = @ConveyanceAllowance,
                FixedAllowance = @FixedAllowance,
                Bonus = @Bonus,
                Arrears = @Arrears,
                OvertimeRate = @OvertimeRate,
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
                UpdatedAt = @UpdatedAt,
                UpdatedBy = @UpdatedBy
            WHERE EmployeeId = @EmployeeId
              AND CompanyId = @CompanyId;
        ";

                var rows = await conn.ExecuteAsync(sql, salary);
                _logger.LogInformation("Updated EmployeeSalary by EmployeeId successfully. EmployeeId: {EmployeeId}, RowsAffected: {Rows}", salary.EmployeeId, rows);
                return rows;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating EmployeeSalary by EmployeeId: {EmployeeId}", salary.EmployeeId);
                throw;
            }
        }


        public async Task<int> BulkInsertOrUpdateAsync(IEnumerable<EmployeeSalaryEntity> salaries)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var affectedRows = 0;

                foreach (var salary in salaries)
                {
                    var existing = await conn.QueryFirstOrDefaultAsync<EmployeeSalaryEntity>(
                        "SELECT EmployeeSalaryEntityID FROM EmployeeSalary WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId",
                        new { salary.EmployeeId, salary.CompanyId });

                    if (existing == null)
                    {
                        await CreateEmployeeSalaryAsync(salary);
                    }
                    else
                    {
                        affectedRows += await UpdateEmployeeSalaryAsync(salary);
                    }
                }

                _logger.LogInformation("Bulk insert/update completed. Total affected: {Rows}", affectedRows);
                return affectedRows;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during bulk insert/update of EmployeeSalary records");
                throw;
            }
        }
    }
}
