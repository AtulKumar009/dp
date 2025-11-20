using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Subscription.Module
{
    public class ModuleSoftwareRepository : BaseRepository, IModuleSoftwareRepository
    {
        private readonly ILogger<ModuleSoftwareRepository> _logger; // ✅ Fixed type

        // ✅ Fixed constructor name
        public ModuleSoftwareRepository(ILogger<ModuleSoftwareRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            try
            {
                return await operation(connection);
            }
            finally
            {
                // Connection auto-disposed
            }
        }

        // ===== CREATE =====
        public async Task<ModuleServices> CreateModuleAsync(ModuleServices module)
        {
            if (module == null)
                throw new ArgumentNullException(nameof(module));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@ModuleName", module.ModuleName);
                    parameters.Add("@Description", module.Description ?? (object)DBNull.Value);
                    parameters.Add("@IsActive", module.IsActive);
                    parameters.Add("@CompanyId", module.CompanyId);

                    const string sql = @"
                        INSERT INTO ModuleServices (ModuleName, Description, IsActive, CompanyId)
                        VALUES (@ModuleName, @Description, @IsActive, @CompanyId);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    var newId = await conn.QuerySingleAsync<int>(sql, parameters);

                    return new ModuleServices
                    {
                        ModuleId = newId,
                        ModuleName = module.ModuleName,
                        Description = module.Description,
                        IsActive = module.IsActive,
                        CompanyId = module.CompanyId
                    };
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create module '{ModuleName}'.", module.ModuleName);
                throw; // Let service layer wrap if needed
            }
        }

        // ===== GET ALL =====
        public async Task<List<ModuleServices>> GetAllModulesAsync()
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = "SELECT ModuleId, ModuleName, Description, IsActive, CompanyId FROM ModuleServices ORDER BY ModuleName";
                    var modules = await conn.QueryAsync<ModuleServices>(sql);
                    return modules.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve all modules.");
                throw;
            }
        }

        // ===== GET BY ID =====
        public async Task<ModuleServices?> GetModuleByIdAsync(int moduleId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = "SELECT ModuleId, ModuleName, Description, IsActive, CompanyId FROM ModuleServices WHERE ModuleId = @ModuleId";
                    return await conn.QuerySingleOrDefaultAsync<ModuleServices>(sql, new { ModuleId = moduleId });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve module with ID {ModuleId}.", moduleId);
                throw;
            }
        }

        // ===== UPDATE =====
        public async Task<ModuleServices> UpdateModuleAsync(ModuleServices module)
        {
            if (module == null)
                throw new ArgumentNullException(nameof(module));
            if (module.ModuleId <= 0)
                throw new ArgumentException("ModuleId must be valid.", nameof(module));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@ModuleId", module.ModuleId);
                    parameters.Add("@ModuleName", module.ModuleName);
                    parameters.Add("@Description", module.Description ?? (object)DBNull.Value);
                    parameters.Add("@IsActive", module.IsActive);
                    parameters.Add("@CompanyId", module.CompanyId ?? (object)DBNull.Value);

                    const string sql = @"
                        UPDATE ModuleServices 
                        SET ModuleName = @ModuleName,
                            Description = @Description,
                            IsActive = @IsActive,
                            CompanyId = @CompanyId
                        WHERE ModuleId = @ModuleId";

                    var rowsAffected = await conn.ExecuteAsync(sql, parameters);
                    if (rowsAffected == 0)
                        throw new KeyNotFoundException($"Module with ID {module.ModuleId} not found.");

                    // Re-fetch to ensure consistency
                    return await GetModuleByIdAsync(module.ModuleId)
                        ?? throw new InvalidOperationException("Module updated but could not be retrieved.");
                });
            }
            catch (Exception ex) when (ex is not KeyNotFoundException && ex is not ArgumentException)
            {
                _logger.LogError(ex, "Failed to update module {ModuleId}.", module.ModuleId);
                throw;
            }
        }
        // ===== GET BY MULTIPLE IDs (Alternative - Simple IN clause) =====
        public async Task<List<ModuleServices>> GetModulesByIdsAsync(List<int> moduleIds)
        {
            if (moduleIds == null || !moduleIds.Any())
                return new List<ModuleServices>();

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    // For small lists, you can use IN clause directly
                    var sql = @"
                SELECT ModuleId, ModuleName, Description, IsActive, CompanyId 
                FROM ModuleServices 
                WHERE ModuleId IN @ModuleIds
                ORDER BY ModuleName";

                    var modules = await conn.QueryAsync<ModuleServices>(sql, new { ModuleIds = moduleIds.Distinct() });
                    return modules.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve modules for IDs: {ModuleIds}", string.Join(", ", moduleIds));
                throw;
            }
        }
        public async Task<List<ModuleServices>> GetModulesByIdAsync(int moduleId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                SELECT ModuleId, ModuleName, Description, IsActive, CompanyId
                FROM ModuleServices
                WHERE ModuleId = @ModuleId";

                    var result = await conn.QueryAsync<ModuleServices>(sql, new { ModuleId = moduleId });
                    return result.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve modules for ModuleId {ModuleId}.", moduleId);
                throw;
            }
        }

        // ===== OPTIONAL: Get by Company (for multi-tenancy) =====
        public async Task<List<ModuleServices>> GetModulesByCompanyAsync(int? companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    string sql;
                    DynamicParameters parameters = new();

                    if (companyId.HasValue)
                    {
                        sql = "SELECT ModuleId, ModuleName, Description, IsActive, CompanyId FROM ModuleServices WHERE CompanyId = @CompanyId OR CompanyId IS NULL ORDER BY ModuleName";
                        parameters.Add("@CompanyId", companyId.Value);
                    }
                    else
                    {
                        sql = "SELECT ModuleId, ModuleName, Description, IsActive, CompanyId FROM ModuleServices WHERE CompanyId IS NULL ORDER BY ModuleName";
                    }

                    var modules = await conn.QueryAsync<ModuleServices>(sql, parameters);
                    return modules.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve modules for company {CompanyId}.", companyId);
                throw;
            }
        }
    }
}