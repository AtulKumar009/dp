using Dapper;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class ApprovalRuleRoleRepository : BaseRepository, IApprovalRuleRoleRespository
    {

        public async Task<int> CreateApprovalRuleRopeAync(ApprovalRuleRole approvalRuleRole)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RuleId", approvalRuleRole.RuleId);
                parameters.Add("@RoleId", approvalRuleRole.RoleId);
                parameters.Add("CompanyId", approvalRuleRole.CompanyId);
                parameters.Add("@SequenceOrder", approvalRuleRole.SequenceOrder);
                var sql = @"
            INSERT INTO ApprovalRuleRoles (RuleId, RoleId, SequenceOrder, CompanyId)
            VALUES (@RuleId, @RoleId, @SequenceOrder, @CompanyId);
            SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;

            }
        }
        public async Task<ApprovalRuleRole?> GetRuleByRequestTypeAsync(int requestTypeId, int companyId)
        {
            try
            {
                using var connection = CreateConnection();

                // 1️⃣ Join RequestTypeMaster to ApprovalRules via RequestTypeName
                // 2️⃣ Then join ApprovalRuleRoles to ApprovalRules via RuleId
                string sql = @"
            SELECT TOP 1 arr.*, ar.RuleId, ar.RequestType, ar.AllowCustomApprover
            FROM ApprovalRuleRoles arr
            INNER JOIN ApprovalRules ar ON ar.RuleId = arr.RuleId
            INNER JOIN RequestTypeMaster rtm ON rtm.RequestTypeName = ar.RequestType
            WHERE rtm.RequestTypeId = @RequestTypeId
              AND arr.CompanyId = @CompanyId
            ORDER BY arr.SequenceOrder ASC
        ";

                return await connection.QueryFirstOrDefaultAsync<ApprovalRuleRole>(sql,
                    new { RequestTypeId = requestTypeId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetRuleByRequestTypeAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<ApprovalRuleRole>> GetRuleRolesByRuleIdAsync(int ruleId, int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = @"
            SELECT *
            FROM ApprovalRuleRoles
            WHERE RuleId = @RuleId AND CompanyId = @CompanyId
            ORDER BY SequenceOrder ASC";

                return await connection.QueryAsync<ApprovalRuleRole>(sql, new { RuleId = ruleId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetRuleRolesByRuleIdAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<ApprovalRuleRole>> GetAllApprovalRuleRolesAsync(int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = "Select * from ApprovalRuleRoles  WHERE CompanyId = @CompanyId";
                return await connection.QueryAsync<ApprovalRuleRole>(sql , new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<ApprovalRuleRole> GetRuleByApproverIdAsync(int approverId, int companyId)
        {

            const string sql = @"
        SELECT arr.*
        FROM ApprovalRuleRoles arr
        INNER JOIN EmployeeRoleMapping em ON em.RoleId = arr.RoleId
        WHERE em.EmployeeId = @ApproverId AND arr.CompanyId = @CompanyId";

            using (var cconnection = CreateConnection())
            {
                return await cconnection.QueryFirstOrDefaultAsync<ApprovalRuleRole>(sql, new { ApproverId = approverId, CompanyId = companyId });
            }
        }

        public async Task<ApprovalRuleRole?> GetByRoleIdAsync(int roleId, int companyId)
            {
                using var connection = CreateConnection();
                string sql = @"SELECT TOP 1 * 
                       FROM ApprovalRuleRoles 
                       WHERE RoleId = @RoleId AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<ApprovalRuleRole>(sql, new { RoleId = roleId, CompanyId = companyId });
            }
        
    }
}
