using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.PunchType;
using HIT.DAL.Models.PunchTypeMaster;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.PunchType
{
    public class PunchTypeRepository : BaseRepository, IPunchTypeRepository
    {
        public async Task<int> CreatePunchTypeAsync(PunchTypeMaster punchType)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", punchType.CompanyId);
                parameters.Add("@Code", punchType.Code);
                parameters.Add("@Name", punchType.Name);
                parameters.Add("@Category", punchType.Category);
                parameters.Add("@IsActive", punchType.IsActive);
                parameters.Add("@CreatedOn", punchType.CreatedOn);
                parameters.Add("CreatedBy", punchType.CreatedBy);

                var query = @"
                    INSERT INTO PunchTypes (CompanyId, Code, Name, Category, IsActive, CreatedOn,CreatedBy)
                    VALUES (@CompanyId, @Code, @Name, @Category, @IsActive, @CreatedOn , @CreatedBy);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var id = await connection.ExecuteScalarAsync<int>(query, parameters);
                return id;
            }
            catch (Exception ex)
            {
                // log error if you have a logger
                throw new Exception("Error while creating PunchType", ex);
            }
        }

        public async Task<List<PunchTypeMaster>> GetAllPunchTypesAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var query = @"
                    SELECT PunchTypeId, CompanyId, Code, Name, Category, IsActive, CreatedOn ,CreatedBy
                    FROM PunchTypes
                    WHERE CompanyId = @CompanyId
                    ORDER BY CreatedOn DESC;";

                var punchTypes = await connection.QueryAsync<PunchTypeMaster>(query, new { CompanyId = companyId });
                return punchTypes.AsList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching PunchTypes", ex);
            }
        }

        public async Task<PunchTypeMaster?> GetPunchTypeByIdAsync(int punchTypeId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var query = @"
                    SELECT PunchTypeId, CompanyId, Code, Name, Category, IsActive, CreatedOn , CreatedBy
                    FROM PunchTypes
                    WHERE PunchTypeId = @PunchTypeId AND CompanyId = @CompanyId;";

                var punchType = await connection.QueryFirstOrDefaultAsync<PunchTypeMaster>(query,
                                new { PunchTypeId = punchTypeId, CompanyId = companyId });

                return punchType;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching PunchType by Id", ex);
            }
        }
    }
}
