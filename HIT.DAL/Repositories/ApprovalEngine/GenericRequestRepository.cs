using Dapper;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class GenericRequestRepository : BaseRepository, IGenericRequestRepository
    {
        // ✅ Get GenericRequest by ID (needed for approval sync)
        public async Task<GenericRequestMaster> GetGenericRequestByIdAsync(int genericRequestId, int companyId)
        {
            try
            {
                const string sql = @"
                    SELECT GenericRequestId, RequestTypeId, EmployeeId, CompanyId, 
                           StatusId, CreatedOn, UpdatedOn, IsActive, ReferenceId
                    FROM GenericRequestMaster
                    WHERE GenericRequestId = @GenericRequestId 
                      AND CompanyId = @CompanyId 
                      AND IsActive = 1";

                using var connection = CreateConnection();
                return await connection.QueryFirstOrDefaultAsync<GenericRequestMaster>(
                    sql, new { GenericRequestId = genericRequestId, CompanyId = companyId }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetGenericRequestByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        // ✅ Get All Generic Requests for a Company
        public async Task<IEnumerable<GenericRequestMaster>> GetAllGenericRequestsByCompanyAsync(int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                const string sql = @"
                    SELECT GenericRequestId, RequestTypeId, EmployeeId, CompanyId, 
                           StatusId, CreatedOn, UpdatedOn, IsActive, ReferenceId
                    FROM GenericRequestMaster
                    WHERE CompanyId = @CompanyId 
                      AND IsActive = 1
                    ORDER BY CreatedOn DESC";

                var result = await connection.QueryAsync<GenericRequestMaster>(sql, new { CompanyId = companyId });
                return result?.ToList() ?? new List<GenericRequestMaster>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllGenericRequestsByCompanyAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<GenericRequestMaster?> GetByIdAsync(int genericRequestId)
        {
            try
            {
                using var connection = CreateConnection();
                const string sql = @"
                    SELECT * 
                    FROM GenericRequestMaster 
                    WHERE GenericRequestId = @GenericRequestId";

                return await connection.QueryFirstOrDefaultAsync<GenericRequestMaster>(
                    sql, new { GenericRequestId = genericRequestId }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateStatusAsync(int genericRequestId, int statusId)
        {
            try
            {
                using var connection = CreateConnection();
                const string sql = @"
                    UPDATE GenericRequestMaster 
                    SET StatusId = @StatusId, 
                        UpdatedOn = GETUTCDATE()
                    WHERE GenericRequestId = @GenericRequestId";

                await connection.ExecuteAsync(sql, new { GenericRequestId = genericRequestId, StatusId = statusId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateStatusAsync failed: {ex.Message}");
                throw;
            }
        }

        // ✅ Update GenericRequest (for status sync with approval)
        public async Task UpdateGenericRequestAsync(GenericRequestMaster model)
        {
            try
            {
                const string sql = @"
                    UPDATE GenericRequestMaster
                    SET StatusId = @StatusId,
                        UpdatedOn = @UpdatedOn
                    WHERE GenericRequestId = @GenericRequestId 
                      AND CompanyId = @CompanyId";

                using var connection = CreateConnection();
                await connection.ExecuteAsync(sql, model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateGenericRequestAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreateGeneraicMastersync(GenericRequestMaster model)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RequestTypeId", model.RequestTypeId);
                parameters.Add("@EmployeeId", model.EmployeeId);
                parameters.Add("@CompanyId", model.CompanyId);
                parameters.Add("@StatusId", model.StatusId);
                parameters.Add("@ReferenceId", model.ReferenceId);
                parameters.Add("@CreatedOn", model.CreatedOn);
                parameters.Add("@IsActive", model.IsActive);

                const string sql = @"
                    INSERT INTO GenericRequestMaster 
                        (RequestTypeId, EmployeeId, CompanyId, StatusId, ReferenceId, CreatedOn, IsActive)
                    VALUES 
                        (@RequestTypeId, @EmployeeId, @CompanyId, @StatusId, @ReferenceId, @CreatedOn, @IsActive);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CreateGeneraicMastersync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<List<GenericRequestWithDetailsModel>> GetRequestsByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                Console.WriteLine($"[REPO] Fetching requests for EmployeeId: {employeeId}, CompanyId: {companyId}");

                using var connection = CreateConnection();

                const string sql = @"
                    SELECT 
                        gr.GenericRequestId,
                        gr.RequestTypeId,
                        gr.EmployeeId,
                        gr.CompanyId,
                        gr.StatusId,
                        gr.CreatedOn,
                        gr.IsActive,
                        rt.RequestTypeName,
                        rt.RequestTypeCode,
                        am.ApprovalId,
                        am.ApproverId,
                        am.Comments AS ApprovalComments,
                        am.CreatedOn AS ApprovalCreatedOn
                    FROM GenericRequestMaster gr
                    INNER JOIN RequestTypeMaster rt ON rt.RequestTypeId = gr.RequestTypeId
                    LEFT JOIN ApprovalMaster am 
                        ON am.GenericRequestId = gr.GenericRequestId AND am.IsActive = 1
                    WHERE gr.EmployeeId = @EmployeeId 
                      AND gr.CompanyId = @CompanyId 
                      AND gr.IsActive = 1
                    ORDER BY gr.CreatedOn DESC";

                var result = await connection.QueryAsync<GenericRequestWithDetailsModel>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetRequestsByEmployeeIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<GenericRequestMaster>> GetByReferenceIdsAsync(IEnumerable<int> referenceIds)
        {
            try
            {
                if (referenceIds == null || !referenceIds.Any())
                    return new List<GenericRequestMaster>();

                using var connection = CreateConnection();
                const string sql = "SELECT * FROM GenericRequestMaster WHERE ReferenceId IN @ReferenceIds";

                var result = await connection.QueryAsync<GenericRequestMaster>(sql, new { ReferenceIds = referenceIds });
                return result ?? new List<GenericRequestMaster>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetByReferenceIdsAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<GenericRequestMaster>> GetAllGenericRequestMastersAsync(int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                const string sql = "SELECT * FROM GenericRequestMaster where companyId = @companyId ";
                return await connection.QueryAsync<GenericRequestMaster>(sql , new { companyId  = @companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllGenericRequestMastersAsync failed: {ex.Message}");
                throw;
            }
        }
    }
}
