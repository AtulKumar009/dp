using HIT.DAL.db;
using HIT.DAL.Interfaces.ShiftMapping;
using HIT.DAL.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ShiftMapping
{
    public class EmployeeShiftMappingRepository : BaseRepository, IEmployeeShiftMappingRepository
    {
        public async Task<int> AssignShiftToEmployeeAsync(int employeeId, int shiftId, int companyId, int createdBy, DateTime effectiveFrom, DateTime? effectiveTo)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = @"
                INSERT INTO EmployeeShiftMapping 
                    (EmployeeId, ShiftId, CompanyId, EffectiveFrom, EffectiveTo) 
                VALUES (@EmployeeId, @ShiftId, @CompanyId, @EffectiveFrom, @EffectiveTo);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var parameters = new
            {
                EmployeeId = employeeId,
                ShiftId = shiftId,
                CompanyId = companyId,
                EffectiveFrom = effectiveFrom,
                EffectiveTo = effectiveTo
            };

            return await conn.ExecuteScalarAsync<int>(sql, parameters);
        }

        public async Task<EmployeeShiftMapping?> GetByIdAsync(int employeeShiftId)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = "SELECT * FROM EmployeeShiftMapping WHERE EmployeeShiftId = @EmployeeShiftId;";
            return await conn.QueryFirstOrDefaultAsync<EmployeeShiftMapping>(sql, new { EmployeeShiftId = employeeShiftId });
        }

        public async Task<IEnumerable<EmployeeShiftMapping>> GetAllAsync(int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = "SELECT * FROM EmployeeShiftMapping WHERE CompanyId = @CompanyId;";
            return await conn.QueryAsync<EmployeeShiftMapping>(sql, new { CompanyId = companyId });
        }

        public async Task<IEnumerable<EmployeeShiftMapping>> GetByEmployeeAsync(int employeeId, int companyId, DateTime? onDate = null)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = @"
                SELECT * 
                FROM EmployeeShiftMapping
                WHERE EmployeeId = @EmployeeId 
                  AND CompanyId = @CompanyId
                 
                ;";

            return await conn.QueryAsync<EmployeeShiftMapping>(sql, new
            {
                EmployeeId = employeeId,
                CompanyId = companyId,
                OnDate = onDate ?? DateTime.Today
            });
        }
    }
}
