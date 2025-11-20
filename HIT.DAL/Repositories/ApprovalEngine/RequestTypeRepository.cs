using Dapper;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class RequestTypeRepository : IRequestTypeRepository
    {
        private readonly string _connectionString;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RequestTypeRepository> _logger;

        public RequestTypeRepository(IConfiguration configuration, IMemoryCache cache, ILogger<RequestTypeRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _cache = cache;
            _logger = logger;
        }

        public async Task<RequestTypeMaster?> GetByIdAsync(int requestTypeId)
        {
            string cacheKey = $"RequestType_{requestTypeId}";

            if (_cache.TryGetValue(cacheKey, out RequestTypeMaster cachedRequestType))
            {
                _logger.LogInformation("[CACHE HIT] RequestTypeId: {RequestTypeId}", requestTypeId);
                return cachedRequestType;
            }

            _logger.LogInformation("[CACHE MISS] Fetching RequestTypeId: {RequestTypeId} from DB", requestTypeId);

            using var connection = new SqlConnection(_connectionString);
            const string sql = @"
                SELECT RequestTypeId,
                       RequestTypeName,
                       RequestTypeCode,
                       CompanyId,
                       CreatedBy,
                       CreatedOn,
                       UpdatedOn
                FROM RequestTypeMaster 
                WHERE RequestTypeId = @RequestTypeId";

            var requestType = await connection.QueryFirstOrDefaultAsync<RequestTypeMaster>(
                sql,
                new { RequestTypeId = requestTypeId }
            );

            if (requestType != null)
            {
                _cache.Set(cacheKey, requestType, TimeSpan.FromMinutes(30));
                _logger.LogInformation("[CACHED] RequestTypeId: {RequestTypeId}, Code: {RequestTypeCode}", 
                    requestTypeId, requestType.RequestTypeCode);
            }

            return requestType;
        }

        public async Task<string?> GetRequestTypeNameByIdAsync(int requestTypeId)
        {
            string cacheKey = $"RequestTypeName_{requestTypeId}";

            if (_cache.TryGetValue(cacheKey, out string cachedName))
            {
                _logger.LogInformation("[CACHE HIT] RequestTypeName for Id: {RequestTypeId}", requestTypeId);
                return cachedName;
            }

            using var connection = new SqlConnection(_connectionString);
            const string sql = @"SELECT TOP 1 RequestTypeName 
                                 FROM RequestTypeMaster 
                                 WHERE RequestTypeId = @RequestTypeId";

            var typeName = await connection.QueryFirstOrDefaultAsync<string?>(sql, new { RequestTypeId = requestTypeId });

            if (!string.IsNullOrEmpty(typeName))
            {
                _cache.Set(cacheKey, typeName, TimeSpan.FromMinutes(10));
                _logger.LogInformation("[CACHED] RequestTypeName for Id: {RequestTypeId}, Name: {TypeName}", 
                    requestTypeId, typeName);
            }

            return typeName;
        }

        public async Task<string?> GetRequestTypeNameByGenericIdAsync(int requestTypeId)
        {
            string cacheKey = $"RequestTypeName_Generic_{requestTypeId}";

            if (_cache.TryGetValue(cacheKey, out string cachedName))
            {
                _logger.LogInformation("[CACHE HIT - Generic] RequestTypeId: {RequestTypeId}", requestTypeId);
                return cachedName;
            }

            using var connection = new SqlConnection(_connectionString);
            const string sql = @"SELECT RequestTypeName
                                 FROM RequestTypeMaster
                                 WHERE RequestTypeId = @RequestTypeId";

            var typeName = await connection.QueryFirstOrDefaultAsync<string?>(sql, new { RequestTypeId = requestTypeId });

            if (!string.IsNullOrEmpty(typeName))
            {
                _cache.Set(cacheKey, typeName, TimeSpan.FromMinutes(10));
                _logger.LogInformation("[CACHED - Generic] RequestTypeId: {RequestTypeId}, Name: {TypeName}", 
                    requestTypeId, typeName);
            }

            return typeName;
        }
    }
}
