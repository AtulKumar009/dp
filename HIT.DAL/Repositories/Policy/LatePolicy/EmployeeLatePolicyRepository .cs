using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.LatePolicy;
using HIT.DAL.Models.Policy.Attendance;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.LatePolicy
{
    public class EmployeeLatePolicyRepository : BaseRepository, IEmployeeLatePolicyRepository
    {
        

        public async Task AssignPolicyToEmployeeAsync(int employeeId, int latePolicyId, int companyId)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"
                INSERT INTO EmployeeLatePolicy (EmployeeId, LatePolicyId, CompanyId)
                VALUES (@EmployeeId, @LatePolicyId, @CompanyId)";
            await connection.ExecuteAsync(sql, new { EmployeeId = employeeId, LatePolicyId = latePolicyId, CompanyId = companyId });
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
                        ON lp.LatePolicyId = elp.LatePolicyId
                    WHERE elp.EmployeeId = @EmployeeId
                      AND lp.IsActive = 1
                      AND lp.CompanyId = @CompanyId
                      AND lp.EffectiveFrom <= @AttendanceDate
                      AND (lp.EffectiveTo IS NULL OR lp.EffectiveTo >= @AttendanceDate)
                    ORDER BY lp.EffectiveFrom DESC";

                return await connection.QueryFirstOrDefaultAsync<LatePolicyMaster>(
                    sql, new { EmployeeId = employeeId, AttendanceDate = attendanceDate, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetActiveLatePolicyForEmployeeAsync] ERROR for EmployeeId={employeeId}, Date={attendanceDate}, CompanyId={companyId}: {ex.Message}");
                throw;
            }
        }
    }
}
