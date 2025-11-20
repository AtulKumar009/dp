using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.AttendancePolicy
{
    public class EmployeeAttendancePolicyMappingRepository : BaseRepository, IEmployeeAttendancePolicyMappingRepository
    {
        public async Task<int> AssignPolicyToEmployeeAsync(int employeeId, int policyId, int companyId, int createdBy, DateTime effectiveFrom, DateTime? effectiveTo)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = @"
                INSERT INTO EmployeeAttendancePolicyMapping 
                    (EmployeeId, AttendancePolicyId, CompanyId, EffectiveFrom, EffectiveTo, CreatedBy) 
                VALUES (@EmployeeId, @PolicyId, @CompanyId, @EffectiveFrom, @EffectiveTo, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var parameters = new
            {
                EmployeeId = employeeId,
                PolicyId = policyId,
                CompanyId = companyId,
                EffectiveFrom = effectiveFrom,
                EffectiveTo = effectiveTo,
                CreatedBy = createdBy
            };

            return await conn.ExecuteScalarAsync<int>(sql, parameters);
        }

        public async Task<int?> GetActivePolicyIdForEmployeeAsync(int employeeId, int companyId, DateTime punchDate)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = @"
                SELECT TOP 1 AttendancePolicyId
                FROM EmployeeAttendancePolicyMapping
                WHERE EmployeeId = @EmployeeId
                  AND CompanyId = @CompanyId
                  AND IsActive = 1
                  AND EffectiveFrom <= @PunchDate
                  AND (EffectiveTo IS NULL OR EffectiveTo >= @PunchDate)
                ORDER BY EffectiveFrom DESC;";

            return await conn.QueryFirstOrDefaultAsync<int?>(sql, new { EmployeeId = employeeId, CompanyId = companyId, PunchDate = punchDate });
        }

      /*  public async Task<List<EmployeeAttendancePolicyMapping>> GetPoliciesByEmployeeAsync(int employeeId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = @"
                SELECT * 
                FROM EmployeeAttendancePolicyMapping
                WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId;";

            var result = await conn.QueryAsync<EmployeeAttendancePolicyMapping>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
            return result.ToList();
        }
      */
        public async Task<bool> RemovePolicyFromEmployeeAsync(int employeeId, int policyId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = @"
                UPDATE EmployeeAttendancePolicyMapping
                SET IsActive = 0
                WHERE EmployeeId = @EmployeeId AND AttendancePolicyId = @PolicyId AND CompanyId = @CompanyId;";

            int rows = await conn.ExecuteAsync(sql, new { EmployeeId = employeeId, PolicyId = policyId, CompanyId = companyId });
            return rows > 0;
        }
        public async Task<IEnumerable<EmployeeAttendancePolicyMapping>> GetPoliciesByEmployeeAsync(int employeeId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();

            var sql = @"
    SELECT 
        m.*,
        p.*,
        e.Id AS EmployeeId,
        e.FullName
    FROM EmployeeAttendancePolicyMapping m
    INNER JOIN AttendancePolicyMaster p 
        ON m.AttendancePolicyId = p.AttendancePolicyId
    INNER JOIN Employees e 
        ON m.EmployeeId = e.Id
    WHERE m.EmployeeId = @EmployeeId 
      AND m.CompanyId = @CompanyId;";

            var mappingDict = new Dictionary<int, EmployeeAttendancePolicyMapping>();

            var result = await conn.QueryAsync<EmployeeAttendancePolicyMapping, AttendancePolicyMaster, Employee, EmployeeAttendancePolicyMapping>(
                sql,
                (mapping, policy, employee) =>
                {
                    // 🔍 Debugging
                    Console.WriteLine($"DEBUG: Employee from SQL => Id={employee?.Id}, FullName={employee?.FullName}");
                    Console.WriteLine($"DEBUG: Policy from SQL   => Id={policy?.AttendancePolicyId}, Name={policy?.PolicyName}");
                    Console.WriteLine($"DEBUG: Mapping from SQL  => MappingId={mapping?.MappingId}, EmployeeId={mapping?.EmployeeId}");

                    if (!mappingDict.TryGetValue(mapping.MappingId, out var existingMapping))
                    {
                        existingMapping = mapping;
                        mappingDict.Add(mapping.MappingId, existingMapping);
                    }

                    existingMapping.AttendancePolicyMaster = policy;

                    // ✅ flatten employee & policy names into mapping
                    existingMapping.EmployeeName = employee?.FullName;
                    existingMapping.AttendancePolicyId = policy?.AttendancePolicyId ?? 0;
                    existingMapping.CompanyId = policy?.CompanyId ?? 0;
                    //existingMapping.PolicyName = policy?.PolicyName;

                    return existingMapping;
                },
                new { EmployeeId = employeeId, CompanyId = companyId },
                splitOn: "AttendancePolicyId,EmployeeId"
            );

            // 🔍 Final check on the mapped results
            foreach (var m in mappingDict.Values)
            {
                Console.WriteLine($"FINAL DEBUG => MappingId={m.MappingId}, EmpName={m.EmployeeName}, PolicyName={m.AttendancePolicyMaster?.PolicyName}");
            }

            return mappingDict.Values;
        }

    }
}
