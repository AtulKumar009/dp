using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Salary
{
    public class SalaryRepository : ISalaryRepository
    {
        private readonly string _connectionString;

        public SalaryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task UpdatePFAsync(int employeeId, int year, int month, decimal pfAmount)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"UPDATE SalaryDetails
                            SET PFEmployee = @PFAmount
                            WHERE EmployeeId = @EmployeeId
                              AND Year = @Year
                              AND Month = @Month";
                await conn.ExecuteAsync(sql, new { employeeId, year, month, PFAmount = pfAmount });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating PF for EmployeeId={employeeId}, Year={year}, Month={month}: {ex.Message}", ex);
            }
        }
        public async Task UpdateEmployeeESIAsync(int employeeId, int year, int month, decimal esiAmount)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE SalaryDetails
                    SET ESICEmployee = @ESIAmount,
                        TotalDeductions = TotalDeductions + @ESIAmount,
                        NetSalary = GrossEarnings - (TotalDeductions + @ESIAmount)
                    WHERE EmployeeId = @EmployeeId
                      AND Year = @Year
                      AND Month = @Month";

                await conn.ExecuteAsync(sql, new { esiAmount, employeeId, year, month });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating ESI for EmployeeId={employeeId}, Year={year}, Month={month}: {ex.Message}", ex);
            }
        }

        public async Task UpdateOTFieldsAsync(
      int salaryId,
      decimal otHours,
      decimal otRate,
      decimal otAmount,
      decimal specialAllowance,
      decimal adjustedOTHours,
      decimal adjustedOTAmount,
      decimal overflowHours,
      decimal overflowAmount,
      decimal bonus 
  )
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"
        UPDATE SalaryDetails
        SET OvertimeHours = @otHours,
            OvertimeRate = @otRate,
            OvertimeAmount = @otAmount,
            SpecialAllowance = @specialAllowance,
            AdjustedOvertimeHours = @adjustedOTHours,
            AdjustedOvertimeAmount = @adjustedOTAmount,
            OverflowHours = @overflowHours,
            OverflowAmount = @overflowAmount,
            Bonus = @bonus, 
            UpdatedAt = GETUTCDATE()
        WHERE SalaryId = @salaryId";

                await conn.ExecuteAsync(sql, new
                {
                    otHours,
                    otRate,
                    otAmount,
                    specialAllowance,
                    adjustedOTHours,
                    adjustedOTAmount,
                    overflowHours,
                    overflowAmount,
                    bonus,    
                    salaryId
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating OT fields for SalaryId={salaryId}: {ex.Message}", ex);
            }
        }

        public async Task<SalaryEntity> InsertOrUpdateSalaryAsync(SalaryEntity request)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);

                var sql = @"
    DECLARE @Gross decimal(18,2), @TotalDeduction decimal(18,2), @Net decimal(18,2), @CTCValue decimal(18,2);

    SET @Gross = @BasicSalary + @HRA + @ConveyanceAllowance + @FixedAllowance + @Bonus + @Arrears + (@OvertimeHours * @OvertimeRate) + @LeaveEncashment + @SpecialAllowance;
    SET @TotalDeduction = @PFEmployee + @ESICEmployee + @ProfessionalTax + @TDS + @LoanRepayment + @OtherDeductions;
    SET @Net = @Gross - @TotalDeduction;
    SET @CTCValue = @Gross;  -- renamed from @CTC to @CTCValue

    IF EXISTS (
        SELECT 1 FROM SalaryDetails 
        WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year AND CompanyId = @CompanyId
    )
    BEGIN
        UPDATE SalaryDetails
        SET 
            EmployeeCategory = @EmployeeCategory,
            BasicSalary = @BasicSalary,
            HRA = @HRA,
            ConveyanceAllowance = @ConveyanceAllowance,
            FixedAllowance = @FixedAllowance,
            Bonus = @Bonus,
            Arrears = @Arrears,
            OvertimeHours = @OvertimeHours,
            OvertimeRate = @OvertimeRate,
            LeaveEncashment = @LeaveEncashment,
            SpecialAllowance = @SpecialAllowance,
            PFEmployee = @PFEmployee,
            ESICEmployee = @ESICEmployee,
            ProfessionalTax = @ProfessionalTax,
            TDS = @TDS,
            LoanRepayment = @LoanRepayment,
            OtherDeductions = @OtherDeductions,
            AbsentDays = @AbsentDays,
            TotalWorkingDays = @TotalWorkingDays,
            Status = @Status,
            PaymentDate = @PaymentDate,
            GrossEarnings = @Gross,
            TotalDeductions = @TotalDeduction,
            NetSalary = @Net,
            CTC = @CTCValue,
            UpdatedAt = GETDATE(),
            UpdatedBy = @UpdatedBy
        WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year AND CompanyId = @CompanyId;
    END
    ELSE
    BEGIN
        INSERT INTO SalaryDetails(
            EmployeeId, Month, Year, EmployeeCategory, BasicSalary, HRA, ConveyanceAllowance,
            FixedAllowance, Bonus, Arrears, OvertimeHours, OvertimeRate, LeaveEncashment, SpecialAllowance,
            PFEmployee, ESICEmployee, ProfessionalTax, TDS, LoanRepayment, OtherDeductions,
            AbsentDays, TotalWorkingDays, Status, PaymentDate, GrossEarnings, TotalDeductions, NetSalary, CTC,
            CreatedAt, CreatedBy, UpdatedAt, UpdatedBy, CompanyId
        )
        VALUES(
            @EmployeeId, @Month, @Year, @EmployeeCategory, @BasicSalary, @HRA, @ConveyanceAllowance,
            @FixedAllowance, @Bonus, @Arrears, @OvertimeHours, @OvertimeRate, @LeaveEncashment, @SpecialAllowance,
            @PFEmployee, @ESICEmployee, @ProfessionalTax, @TDS, @LoanRepayment, @OtherDeductions,
            @AbsentDays, @TotalWorkingDays, @Status, @PaymentDate, @Gross, @TotalDeduction, @Net, @CTCValue,
            GETDATE(), @CreatedBy, GETDATE(), @UpdatedBy, @CompanyId
        );
    END;

    SELECT TOP 1 * 
    FROM SalaryDetails 
    WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year AND CompanyId = @CompanyId;
";

                return await conn.QueryFirstOrDefaultAsync<SalaryEntity>(sql, request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting or updating salary for EmployeeId={request.EmployeeId}, Month={request.Month}, Year={request.Year}: {ex.Message}", ex);
            }
        }
        public async Task<IEnumerable<SalaryEntity>> GetAllSalariesByCompanyAsync(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"SELECT s.SalaryId, s.EmployeeId, e.EmployeeCode ,e.FullName AS EmployeeName, c.CompanyName, s.EmployeeCategory, s.Month, s.Year,
                            s.BasicSalary, s.HRA, s.ConveyanceAllowance, s.FixedAllowance, s.Bonus, s.Arrears, s.OvertimeHours,
                            s.OvertimeRate, s.OvertimeAmount, s.LeaveEncashment, s.SpecialAllowance, s.PFEmployee, s.ESICEmployee,
                            s.ProfessionalTax, s.TDS, s.LoanRepayment, s.OtherDeductions, s.AbsentDays, s.TotalWorkingDays,
                            s.Status, s.PaymentDate, s.GrossEarnings, s.TotalDeductions, s.NetSalary, s.CTC, s.CreatedAt,
                            s.UpdatedAt, s.CompanyId
                            FROM SalaryDetails s
                            INNER JOIN Employees e ON s.EmployeeId = e.Id
                            INNER JOIN CompanyMasters c ON s.CompanyId = c.CompanyId
                            WHERE s.CompanyId = @companyId
                            ORDER BY s.SalaryId;";
                return await conn.QueryAsync<SalaryEntity>(sql, new { companyId });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all salaries for CompanyId={companyId}: {ex.Message}", ex);
            }
        }

        public async Task<SalaryEntity?> GetSalaryByIdAsync(int salaryId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"SELECT * FROM SalaryDetails WHERE SalaryId = @salaryId AND CompanyId = @companyId;";
                return await conn.QueryFirstOrDefaultAsync<SalaryEntity>(sql, new { salaryId, companyId });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salary for SalaryId={salaryId}, CompanyId={companyId}: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<SalaryEntity>> GetSalaryByEmployeeAsync(int employeeId, int year, int month)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var sql = @"SELECT SalaryId, EmployeeId, Month, Year, EmployeeCategory, BasicSalary, HRA,
                            ConveyanceAllowance, FixedAllowance, Bonus, Arrears, OvertimeHours, OvertimeRate, OvertimeAmount,
                            LeaveEncashment, SpecialAllowance, PFEmployee, ESICEmployee, ProfessionalTax, TDS, LoanRepayment,
                            OtherDeductions, AbsentDays, TotalWorkingDays, Status, PaymentDate, GrossEarnings, TotalDeductions,
                            NetSalary, CTC, CreatedAt, UpdatedAt
                            FROM SalaryDetails
                            WHERE EmployeeId = @employeeId AND Month = @month AND Year = @year;";
                return await conn.QueryAsync<SalaryEntity>(sql, new { employeeId, month, year });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salary for EmployeeId={employeeId}, Month={month}, Year={year}: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<(int Month, int Year)>> GetSalaryPeriodsByEmployeeAsync(int employeeId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var sql = @"SELECT DISTINCT [Month], [Year] FROM SalaryDetails WHERE EmployeeId = @employeeId ORDER BY [Year] DESC, [Month] DESC;";
                return await conn.QueryAsync<(int Month, int Year)>(sql, new { employeeId });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching salary periods for EmployeeId={employeeId}: {ex.Message}", ex);
            }
        }

        public async Task<SalaryEntity?> GetSalaryForEmployeeAsync(int employeeId, int year, int month)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"SELECT TOP 1 * 
                        FROM SalaryDetails
                        WHERE EmployeeId = @employeeId
                          AND Year = @year
                          AND Month = @month";
            return await conn.QueryFirstOrDefaultAsync<SalaryEntity>(sql, new { employeeId, year, month });
        }

        public async Task<List<SalaryEntity>> GetAllSalaryByMonthAsync(int companyId, int month)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"
                SELECT s.*, e.FullName AS EmployeeName
                FROM SalaryDetails s
                INNER JOIN Employees e ON s.EmployeeId = e.Id
                WHERE s.CompanyId = @companyId AND s.Month = @month
                ORDER BY s.EmployeeId";

            var result = await conn.QueryAsync<SalaryEntity, string, SalaryEntity>(
                sql,
                (salary, employeeName) =>
                {
                    salary.EmployeeName = employeeName;
                    return salary;
                },
                new { companyId, month },
                splitOn: "EmployeeName"
            );
            return result.AsList();
        }
        public async Task BulkInsertOrUpdateSalariesByCodeAsync(IEnumerable<SalaryEntity> salaries)
        {
            if (salaries == null || !salaries.Any())
                throw new ArgumentException("No salaries provided for bulk insert/update.");

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var transaction = conn.BeginTransaction();

            foreach (var salary in salaries)
            {
                // Map EmployeeCode -> EmployeeId
                var employeeId = await conn.ExecuteScalarAsync<int?>(
                    "SELECT Id FROM Employees WHERE EmployeeCode = @Code",
                    new { Code = salary.EmployeeCode }, transaction);

                if (employeeId == null)
                {
                    Console.WriteLine($"[WARN] EmployeeCode '{salary.EmployeeCode}' not found. Skipping row.");
                    continue;
                }

                salary.EmployeeId = employeeId.Value;

                // Ensure CompanyId is always set (fallback if somehow null)
                if (salary.CompanyId == 0)
                {
                    salary.CompanyId = await conn.ExecuteScalarAsync<int>(
                        "SELECT CompanyId FROM Employees WHERE Id = @Id",
                        new { Id = salary.EmployeeId }, transaction);
                }

                var sql = @"
DECLARE @Gross decimal(18,2), @TotalDeduction decimal(18,2), @Net decimal(18,2), @CTCValue decimal(18,2);

SET @Gross = @BasicSalary + @HRA + @ConveyanceAllowance + @FixedAllowance + @Bonus + @Arrears + 
             (@OvertimeHours * @OvertimeRate) + @LeaveEncashment + @SpecialAllowance;

SET @TotalDeduction = @PFEmployee + @ESICEmployee + @ProfessionalTax + @TDS + @LoanRepayment + @OtherDeductions;
SET @Net = @Gross - @TotalDeduction;
SET @CTCValue = @Gross;

IF EXISTS (
    SELECT 1 FROM SalaryDetails 
    WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year AND CompanyId = @CompanyId
)
BEGIN
    UPDATE SalaryDetails
    SET 
        EmployeeCategory = @EmployeeCategory,
        BasicSalary = @BasicSalary,
        HRA = @HRA,
        ConveyanceAllowance = @ConveyanceAllowance,
        FixedAllowance = @FixedAllowance,
        Bonus = @Bonus,
        Arrears = @Arrears,
        OvertimeHours = @OvertimeHours,
        OvertimeRate = @OvertimeRate,
        LeaveEncashment = @LeaveEncashment,
        SpecialAllowance = @SpecialAllowance,
        PFEmployee = @PFEmployee,
        ESICEmployee = @ESICEmployee,
        ProfessionalTax = @ProfessionalTax,
        TDS = @TDS,
        LoanRepayment = @LoanRepayment,
        OtherDeductions = @OtherDeductions,
        AbsentDays = @AbsentDays,
        TotalWorkingDays = @TotalWorkingDays,
        Status = @Status,
        PaymentDate = @PaymentDate,
        GrossEarnings = @Gross,
        TotalDeductions = @TotalDeduction,
        NetSalary = @Net,
        CTC = @CTCValue,
        UpdatedAt = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year AND CompanyId = @CompanyId;
END
ELSE
BEGIN
    INSERT INTO SalaryDetails(
        EmployeeId, Month, Year, EmployeeCategory, BasicSalary, HRA, ConveyanceAllowance,
        FixedAllowance, Bonus, Arrears, OvertimeHours, OvertimeRate, LeaveEncashment, SpecialAllowance,
        PFEmployee, ESICEmployee, ProfessionalTax, TDS, LoanRepayment, OtherDeductions,
        AbsentDays, TotalWorkingDays, Status, PaymentDate, GrossEarnings, TotalDeductions, NetSalary, CTC,
        CreatedAt, CreatedBy, UpdatedAt, UpdatedBy, CompanyId
    )
    VALUES(
        @EmployeeId, @Month, @Year, @EmployeeCategory, @BasicSalary, @HRA, @ConveyanceAllowance,
        @FixedAllowance, @Bonus, @Arrears, @OvertimeHours, @OvertimeRate, @LeaveEncashment, @SpecialAllowance,
        @PFEmployee, @ESICEmployee, @ProfessionalTax, @TDS, @LoanRepayment, @OtherDeductions,
        @AbsentDays, @TotalWorkingDays, @Status, @PaymentDate, @Gross, @TotalDeduction, @Net, @CTCValue,
        GETDATE(), @CreatedBy, GETDATE(), @UpdatedBy, @CompanyId
    );
END;
";

                await conn.ExecuteAsync(sql, salary, transaction);
            }

            await transaction.CommitAsync();
        }
        public async Task<List<SalaryEntity>> GetAllSalaryByYearAsync(int companyId, int year)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"
                SELECT s.*, e.FullName AS EmployeeName
                FROM SalaryDetails s
                INNER JOIN Employees e ON s.EmployeeId = e.Id
                WHERE s.CompanyId = @companyId AND s.Year = @year
                ORDER BY s.Month, s.EmployeeId";

            var result = await conn.QueryAsync<SalaryEntity>(sql, new { companyId, year });
            return result.AsList();
        }

        public async Task<List<SalaryEntity>> GetSalaryByEmployeeIdAsync(int employeeId, int year, int month, int companyId)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"
                SELECT *
                FROM SalaryDetails
                WHERE CompanyId = @companyId
                  AND EmployeeId = @employeeId
                  AND Year = @year
                  AND Month = @month
                ORDER BY Month, EmployeeId";

            var result = await conn.QueryAsync<SalaryEntity>(sql, new { companyId, employeeId, year, month });
            return result.AsList();
        }
        public async Task<List<SalaryEntity>> GetSalariesWithStatusAsync(int companyId, int year, int month)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
        SELECT s.SalaryId, s.EmployeeId, e.EmployeeCode, e.FullName AS EmployeeName, 
               s.CompanyId, s.Month, s.Year, s.EmployeeCategory, 
               s.BasicSalary, s.HRA, s.ConveyanceAllowance, s.FixedAllowance, s.Bonus, s.Arrears,
               s.OvertimeHours, s.OvertimeRate, s.OvertimeAmount, s.LeaveEncashment, s.SpecialAllowance,
               s.PFEmployee, s.ESICEmployee, s.ProfessionalTax, s.TDS, s.LoanRepayment, s.OtherDeductions,
               s.AbsentDays, s.TotalWorkingDays, s.PaymentDate, s.GrossEarnings, s.TotalDeductions, s.NetSalary, s.CTC,
               s.CreatedAt, s.UpdatedAt, s.Status,
               sm.StatusName 
        FROM SalaryDetails s
        INNER JOIN Employees e ON s.EmployeeId = e.Id
        INNER JOIN StatusMaster sm ON s.Status = sm.StatusId
        WHERE s.CompanyId = @companyId
          AND s.Year = @year
          AND s.Month = @month
        ORDER BY e.FullName";

            var result = await conn.QueryAsync<SalaryEntity>(sql, new { companyId, year, month });
            return result.AsList();
        }

        public async Task UpdateOTByEmployeeCodeAsync(
           string employeeCode,
           int month,
           int year,
           decimal otHours,
           decimal otRate,
           decimal otAmount,
           decimal specialAllowance = 0
       )
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                // Get EmployeeId
                var employeeId = await conn.ExecuteScalarAsync<int?>(
                    "SELECT Id FROM Employees WHERE EmployeeCode = @Code",
                    new { Code = employeeCode }
                );

                if (employeeId == null)
                    throw new Exception($"Employee with code '{employeeCode}' not found.");

                // Check if salary exists
                var salaryExists = await conn.ExecuteScalarAsync<int>(
                    @"SELECT COUNT(1) 
                      FROM SalaryDetails 
                      WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year",
                    new { EmployeeId = employeeId.Value, month, year }
                );

                if (salaryExists == 0)
                    throw new Exception($"Salary record not found for EmployeeCode '{employeeCode}' for {month}/{year}");

                // Update OT fields
                var sql = @"
                    UPDATE SalaryDetails
                    SET OvertimeHours = @otHours,
                        OvertimeRate = @otRate,
                        OvertimeAmount = @otAmount,
                        SpecialAllowance = @specialAllowance,
                        UpdatedAt = GETDATE()
                    WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year";

                await conn.ExecuteAsync(sql, new
                {
                    otHours,
                    otRate,
                    otAmount,
                    specialAllowance,
                    EmployeeId = employeeId.Value,
                    month,
                    year
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating OT for EmployeeCode={employeeCode}, Month={month}, Year={year}: {ex.Message}", ex);
            }
        }

        public async Task<SalaryEntity?> GetSalaryEmployeeIdAsync(int employeeId, int year, int month)
        {
            var sql = @"
        SELECT TOP 1 *
        FROM SalaryDetails
        WHERE EmployeeId = @EmployeeId
          AND Year = @Year
          AND Month = @Month";

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var salary = await conn.QueryFirstOrDefaultAsync<SalaryEntity>(
                sql,
                new { EmployeeId = employeeId, Year = year, Month = month }
            );

            return salary;
        }

        public async Task<SalaryEntity> InsertSalaryAsync(SalaryEntity request)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);

                var sql = @"
            DECLARE @Gross decimal(18,2) = @BasicSalary + @HRA + @ConveyanceAllowance + @FixedAllowance
                                             + @Bonus + @Arrears + (@OvertimeHours * @OvertimeRate)
                                             + @LeaveEncashment + @SpecialAllowance;

            DECLARE @TotalDeduction decimal(18,2) = @PFEmployee + @ESICEmployee + @ProfessionalTax
                                                    + @TDS + @LoanRepayment + @OtherDeductions;

            DECLARE @Net decimal(18,2) = @Gross - @TotalDeduction;

            DECLARE @CTCValue decimal(18,2) = @Gross;

            INSERT INTO SalaryDetails(
                EmployeeId, Month, Year, EmployeeCategory, BasicSalary, HRA, ConveyanceAllowance,
                FixedAllowance, Bonus, Arrears, OvertimeHours, OvertimeRate, OvertimeAmount,
                LeaveEncashment, SpecialAllowance, PFEmployee, ESICEmployee, ProfessionalTax,
                TDS, LoanRepayment, OtherDeductions, AbsentDays, TotalWorkingDays, Status,
                PaymentDate, GrossEarnings, TotalDeductions, NetSalary, CTC, CreatedAt, CreatedBy,
                UpdatedAt, UpdatedBy, CompanyId
            )
            VALUES(
                @EmployeeId, @Month, @Year, @EmployeeCategory, @BasicSalary, @HRA, @ConveyanceAllowance,
                @FixedAllowance, @Bonus, @Arrears, @OvertimeHours, @OvertimeRate, @OvertimeAmount,
                @LeaveEncashment, @SpecialAllowance, @PFEmployee, @ESICEmployee, @ProfessionalTax,
                @TDS, @LoanRepayment, @OtherDeductions, @AbsentDays, @TotalWorkingDays, @Status,
                @PaymentDate, @Gross, @TotalDeduction, @Net, @CTCValue, @CreatedAt, @CreatedBy,
                @UpdatedAt, @UpdatedBy, @CompanyId
            );

            SELECT TOP 1 * FROM SalaryDetails
            WHERE EmployeeId = @EmployeeId AND Month = @Month AND Year = @Year AND CompanyId = @CompanyId;
        ";

                return await conn.QueryFirstOrDefaultAsync<SalaryEntity>(sql, request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting salary for EmployeeId={request.EmployeeId}, Month={request.Month}, Year={request.Year}: {ex.Message}", ex);
            }
        }
    }
}
