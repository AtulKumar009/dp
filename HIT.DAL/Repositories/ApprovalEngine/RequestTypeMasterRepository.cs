using Dapper;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class RequestTypeMasterRepository : BaseRepository, IRequestTypeMasterRepository
    {

        public async Task<string?> GetRequestTypeNameByIdAsync(int requestTypeId)
        {
            using var connection = CreateConnection();
            const string sql = @"SELECT TOP 1 RequestTypeName FROM RequestTypeMaster WHERE RequestTypeId = @RequestTypeId";
            return await connection.QueryFirstOrDefaultAsync<string?>(sql, new { RequestTypeId = requestTypeId });
        }
        public async Task<int> CreateRequestTypeAsync(RequestTypeMaster requestType)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RequestTypeName", requestType.RequestTypeName);
                parameters.Add("@RequestTypeCode", requestType.RequestTypeCode);
                parameters.Add("@CompanyId", requestType.CompanyId);
                parameters.Add("@CreatedBy", requestType.CreatedBy);
                parameters.Add("@CreatedOn", requestType.CreatedOn);

                string sql = @"INSERT INTO RequestTypeMaster
                                (RequestTypeName, RequestTypeCode, CompanyId, CreatedBy, CreatedOn)
                               VALUES
                                (@RequestTypeName, @RequestTypeCode, @CompanyId, @CreatedBy, @CreatedOn);
                               SELECT CAST(SCOPE_IDENTITY() AS int);";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<RequestTypeMaster>> GetAllRequestTypesAsync(int compnayId)
        {

            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM RequestTypeMaster";
                return await connection.QueryAsync<RequestTypeMaster>(sql);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }

        }

        public async Task<int?> GetRequestTypeIdByCodeAsync(int requestTypeCode)
        {
            try
            {
                using var connection = CreateConnection();
                const string sql = @"SELECT TOP 1 RequestTypeId
                             FROM RequestTypeMaster
                             WHERE RequestTypeCode = @RequestTypeCode";

                var typeId = await connection.QueryFirstOrDefaultAsync<int?>(sql, new { RequestTypeCode = requestTypeCode });

                return typeId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching RequestTypeId by code '{requestTypeCode}': {ex.Message}");
                throw;
            }
        }
    }
}
