using Dapper;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Models.ModuleMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ModuleMaster
{
    public class ModuleRepository : BaseRepository,  IModuleRepository
    {
        public async Task<int> CreateAsync(ModuleModel module)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@ModuleName", module.ModuleName);
                parameters.Add("@Description", module.Description);
                parameters.Add("@IsActive", module.IsActive);
                parameters.Add("@CreatedAt", module.CreatedAt);
                parameters.Add("@CreatedBy", module.CreatedBy);
                parameters.Add("@CompanyId", module.CompanyId);

                string sql = @"
                 INSERT INTO Modules 
                   (ModuleName,Description,IsActive , CreatedAt,CreatedBy ,CompanyId)
                    VALUES
                    (@ModuleName ,@Description ,@IsActive ,@CreatedAt , @CreatedBy , @CompanyId);
                    SELECT CAST(SCOPE_IDENTITY()  as int)
                  ";
                return await connection.ExecuteScalarAsync<int>(sql, parameters);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occured: {ex.Message}");
                throw;
            }
        }

       public async Task<IEnumerable<ModuleModel>> GetAllAsync(int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM Modules WHERE CompanyId = @CompanyId ";
                return await connection.QueryAsync<ModuleModel>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<ModuleModel?> GetByIdAsync(int moduleId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM Modules WHERE ModuleId = @ModuleId";
                return await connection.QueryFirstOrDefaultAsync<ModuleModel>(sql, new { ModuleId = moduleId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }
}
