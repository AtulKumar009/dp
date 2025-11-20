using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Document;
using HIT.DAL.Models.Document;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Document
{
    public class DocumnetRepository : BaseRepository, IDocumnetRepository
    {
        private readonly ILogger<DocumnetRepository> _logger;

        public DocumnetRepository(ILogger<DocumnetRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }

        // ===== UPLOAD DOCUMENT =====
        public async Task<int> UploadDocumentAsync(DocumnetModel documnetModel)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    
                    const string sql = @"
                        INSERT INTO Documents
                        (DocumnetModelName, DocumentUrl, Remark, UpdlodedBy, UpdloadeddAt, CompanyId)
                        VALUES (@DocumnetModelName, @DocumentUrl, @Remark, @UpdlodedBy, @UpdloadeddAt, @CompanyId);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    var id = await connection.QuerySingleAsync<int>(sql, documnetModel);
                    return id;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading document '{DocumnetModelName}'", documnetModel.DocumnetModelName);
                throw;
            }
        }

        // ===== GET ALL DOCUMENTS FOR A COMPANY =====
        public async Task<IEnumerable<DocumnetModel>> GetAllUploadDocumentAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM Documents WHERE CompanyId = @CompanyId ORDER BY UpdloadeddAt DESC";
                    var docs = await connection.QueryAsync<DocumnetModel>(sql, new { CompanyId = companyId });
                    return docs;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching uploaded documents for CompanyId {CompanyId}", companyId);
                throw;
            }
        }

        // ===== GET DOCUMENT BY ID FOR A COMPANY =====
        public async Task<DocumnetModel?> GetUploadDocumentByIdAsync(int id, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM Documents WHERE DocumnetModelId = @Id AND CompanyId = @CompanyId";
                    var doc = await connection.QuerySingleOrDefaultAsync<DocumnetModel>(sql, new { Id = id, CompanyId = companyId });
                    return doc;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching document by Id {Id} for CompanyId {CompanyId}", id, companyId);
                throw;
            }
        }

        // ===== GET DOCUMENTS BY EMPLOYEE AND COMPANY =====
        public async Task<IEnumerable<DocumnetModel>> GetUploadedDocumentsByEmployeeId(int employeeId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM Documents WHERE UpdlodedBy = @EmployeeId AND CompanyId = @CompanyId ORDER BY UpdloadeddAt DESC";
                    var docs = await connection.QueryAsync<DocumnetModel>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
                    _logger.LogInformation("Fetched {Count} documents for EmployeeId {EmployeeId}, CompanyId {CompanyId}", docs.Count(), employeeId, companyId);
                    return docs;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching uploaded documents for EmployeeId {EmployeeId} and CompanyId {CompanyId}", employeeId, companyId);
                throw;
            }
        }
    }
}
