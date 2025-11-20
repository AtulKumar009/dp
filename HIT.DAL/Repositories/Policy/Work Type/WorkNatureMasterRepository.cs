using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class WorkNatureMasterRepository : IWorkNatureMasterRepository
    {
        public async Task<int> CreateWorkNatureAsync(WorkNatureMaster workNature)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    INSERT INTO WorkNatureMaster 
                        (WorkNatureName, Description, IsActive, CreatedAt, CreatedBy, CompanyId)
                    VALUES 
                        (@WorkNatureName, @Description, @IsActive, @CreatedAt, @CreatedBy, @CompanyId);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.QuerySingleAsync<int>(sql, workNature);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating work nature: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<WorkNatureMaster>> GetAllWorkNaturesAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM WorkNatureMaster WHERE CompanyId = @CompanyId ORDER BY CreatedAt DESC";
                return await connection.QueryAsync<WorkNatureMaster>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching work natures: " + ex.Message, ex);
            }
        }

        public async Task<WorkNatureMaster?> GetWorkNatureByIdAsync(int id, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM WorkNatureMaster WHERE WorkNatureId = @Id AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<WorkNatureMaster>(sql, new { Id = id, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching work nature by ID: " + ex.Message, ex);
            }
        }

        public async Task<bool> UpdateWorkNatureAsync(WorkNatureMaster workNature)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE WorkNatureMaster
                    SET WorkNatureName = @WorkNatureName,
                        Description = @Description,
                        IsActive = @IsActive,
                        UpdatedBy = @UpdatedBy,
                        UpdatedAt = @UpdatedAt
                    WHERE WorkNatureId = @WorkNatureId AND CompanyId = @CompanyId";

                int rows = await connection.ExecuteAsync(sql, workNature);
                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating work nature: " + ex.Message, ex);
            }
        }
    }
}
