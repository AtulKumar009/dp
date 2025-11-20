using Dapper;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Salary
{
    public class OTSalaryRepository : IOTSalaryRepository
    {
        private readonly string _connectionString;

        public OTSalaryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task UpdateOTFieldsAsync(int salaryId, decimal otHours, decimal otRate, decimal otAmount, decimal specialAllowance)
        {
            var sql = @"
                UPDATE SalaryDetails
                SET OvertimeHours = @OTHours,
                    OvertimeRate = @OTRate,
                    OvertimeAmount = @OTAmount,
                    SpecialAllowance = @SpecialAllowance,
                    UpdatedDate = GETUTCDATE()
                WHERE SalaryId = @SalaryId";

            await using var conn = new SqlConnection(_connectionString);
            await conn.ExecuteAsync(sql, new { SalaryId = salaryId, OTHours = otHours, OTRate = otRate, OTAmount = otAmount, SpecialAllowance = specialAllowance });
        }

        public async Task<SalaryEntity> CreateOrUpdateOTSalaryAsync(SalaryEntity salary)
        {
            var sql = @"
                IF EXISTS (SELECT 1 FROM SalaryDetails WHERE SalaryId = @SalaryId)
                BEGIN
                    UPDATE SalaryDetails
                    SET OvertimeHours = @OvertimeHours,
                        OvertimeRate = @OvertimeRate,
                        OvertimeAmount = @OvertimeAmount,
                        SpecialAllowance = @SpecialAllowance,
                        UpdatedDate = GETDATE()
                    WHERE SalaryId = @SalaryId
                END
                ELSE
                BEGIN
                    INSERT INTO SalaryDetails (EmployeeId, Month, Year, OvertimeHours, OvertimeRate, OvertimeAmount, SpecialAllowance, CreatedAt, UpdatedDate, CompanyId)
                    VALUES (@EmployeeId, @Month, @Year, @OvertimeHours, @OvertimeRate, @OvertimeAmount, @SpecialAllowance, GETDATE(), GETDATE(), @CompanyId)
                END;

                SELECT * FROM SalaryDetails WHERE SalaryId = @SalaryId;";

            await using var conn = new SqlConnection(_connectionString);
            var result = await conn.QueryFirstOrDefaultAsync<SalaryEntity>(sql, salary);
            return result;
        }

        public async Task<SalaryEntity?> GetSalaryByIdAsync(int salaryId)
        {
            var sql = "SELECT * FROM SalaryDetails WHERE SalaryId = @SalaryId";
            await using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<SalaryEntity>(sql, new { SalaryId = salaryId });
        }
    }
}
