using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Models.ApprovalEngine;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.RoleListMaster
{
    public class EmployeeRoleMappingRepository : IEmployeeRoleMappingRepository
    {

        public async Task<int> CreateEmployeeRoleMappingAsync(EmployeeRoleMapping employeeRoleMapping)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", employeeRoleMapping.EmployeeId);
                parameters.Add("@EmployeeName", employeeRoleMapping.EmployeeName);
                parameters.Add("@RoleId", employeeRoleMapping.RoleId);
                parameters.Add("@RoleName", employeeRoleMapping.RoleName);
                parameters.Add("@CompanyId", employeeRoleMapping.CompanyId);
                parameters.Add("@AssignedAt", employeeRoleMapping.AssignedAt);
                parameters.Add("@AssignedBy", employeeRoleMapping.AssignedBy);
                var sql = @"
INSERT INTO EmployeeRoleMapping (EmployeeId, EmployeeName, RoleId, RoleName, CompanyId, AssignedAt, AssignedBy)
VALUES (@EmployeeId, @EmployeeName, @RoleId, @RoleName, @CompanyId, @AssignedAt, @AssignedBy);
SELECT CAST(SCOPE_IDENTITY() as int);";
                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the employee role mapping.", ex);
            }
        }

        public async Task<IEnumerable<EmployeeRoleMapping>> GetAllEmployeeRoleMappingsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"SELECT * 
                    FROM EmployeeRoleMapping
                    WHERE CompanyId = @CompanyId";   // ✅ filter by companyId

                var result = await connection.QueryAsync<EmployeeRoleMapping>(sql, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving employee role mappings.", ex);
            }
        }
        public async Task<List<EmployeeRoleMapping>> GetEmployeesByRoleAsync(int roleId, int companyId)
        {
            using var connection = DbContextHelper.GetConnection();
            using ( connection)
            {
                var sql = @"
            SELECT EmployeeRoleMappingId, EmployeeId, RoleId, CompanyId, 
                   AssignedAt, AssignedBy, RoleName, EmployeeName
            FROM EmployeeRoleMapping
            WHERE RoleId = @RoleId AND CompanyId = @CompanyId";

                var result = await connection.QueryAsync<EmployeeRoleMapping>(
                    sql, new { RoleId = roleId, CompanyId = companyId });

                return result.ToList();
            }
        }
        public async Task<IEnumerable<EmployeeRoleMapping>> GetAllEmployeeRoleMappingsByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
            SELECT * 
            FROM EmployeeRoleMapping
            WHERE EmployeeId = @EmployeeId
              AND CompanyId = @CompanyId";  // ✅ add CompanyId filter

                var result = await connection.QueryAsync<EmployeeRoleMapping>(
                    sql,
                    new { EmployeeId = employeeId, CompanyId = companyId } // pass both params
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving role mappings for EmployeeId {employeeId} in CompanyId {companyId}.", ex);
            }
        }
        public async Task<IEnumerable<(ApprovalRule rule, ApprovalRuleRole ruleRole, EmployeeRoleMapping emp)>>
    GetAllApprovalMappingsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var sql = @"
         SELECT 
    ar.RuleId, ar.RequestType, ar.AllowCustomApprover, ar.CompanyId,
    arr.RuleRoleId, arr.RoleId, arr.SequenceOrder, arr.CompanyId,
    erm.EmployeeRoleMappingId, erm.EmployeeId, erm.EmployeeName, 
    erm.RoleId, erm.RoleName, erm.CompanyId,
    erm.AssignedAt, erm.AssignedBy
FROM ApprovalRules ar
INNER JOIN ApprovalRuleRoles arr 
    ON ar.RuleId = arr.RuleId AND arr.CompanyId = @CompanyId
INNER JOIN EmployeeRoleMapping erm 
    ON arr.RoleId = erm.RoleId AND erm.CompanyId = @CompanyId
WHERE ar.CompanyId = @CompanyId
        ";

                var result = await connection.QueryAsync<ApprovalRule, ApprovalRuleRole, EmployeeRoleMapping, (ApprovalRule, ApprovalRuleRole, EmployeeRoleMapping)>(
                    sql,
                    (rule, ruleRole, emp) => (rule, ruleRole, emp),
                    new { CompanyId = companyId },
                    splitOn: "RuleRoleId,EmployeeRoleMappingId"
                );

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving approval mappings.", ex);
            }
        }

    }
}
