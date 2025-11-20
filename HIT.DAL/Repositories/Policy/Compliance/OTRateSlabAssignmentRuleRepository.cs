using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Compliance
{
    public class OTRateSlabAssignmentRuleRepository : IOTRateSlabAssignmentRuleRepository
    {
        public async Task<IEnumerable<OTRateSlabAssignmentRule>> GetAllAsync()
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"SELECT OTRateSlabAssignmentRuleId, RuleCode, EntityName, ConditionExpression, ErrorMessage, IsEnabled
                    FROM OTRateSlabAssignmentRule";
            return await connection.QueryAsync<OTRateSlabAssignmentRule>(sql);
        }

        public async Task<OTRateSlabAssignmentRule?> GetByIdAsync(int id)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"SELECT OTRateSlabAssignmentRuleId, RuleCode, EntityName, ConditionExpression, ErrorMessage, IsEnabled
                    FROM OTRateSlabAssignmentRule
                    WHERE OTRateSlabAssignmentRuleId = @Id";
            return await connection.QueryFirstOrDefaultAsync<OTRateSlabAssignmentRule>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(OTRateSlabAssignmentRule model)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"INSERT INTO OTRateSlabAssignmentRule 
                    (RuleCode, EntityName, ConditionExpression, ErrorMessage, IsEnabled)
                    VALUES (@RuleCode, @EntityName, @ConditionExpression, @ErrorMessage, @IsEnabled);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
            return await connection.ExecuteScalarAsync<int>(sql, model);
        }

        public async Task<bool> UpdateAsync(OTRateSlabAssignmentRule model)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"UPDATE OTRateSlabAssignmentRule 
                    SET RuleCode = @RuleCode,
                        EntityName = @EntityName,
                        ConditionExpression = @ConditionExpression,
                        ErrorMessage = @ErrorMessage,
                        IsEnabled = @IsEnabled
                    WHERE OTRateSlabAssignmentRuleId = @OTRateSlabAssignmentRuleId";
            return await connection.ExecuteAsync(sql, model) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"DELETE FROM OTRateSlabAssignmentRule WHERE OTRateSlabAssignmentRuleId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }
    }
}
