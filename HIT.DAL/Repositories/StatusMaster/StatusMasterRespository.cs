using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.StatusMaster;
using HIT.DAL.Models.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.StatusMaster
{
    public class StatusMasterRespository :IStatusMasterRespository
    {
        public async Task<int> CreateStatusAsync(StatusMasterModel status)
        {
            using var connection = DbContextHelper.GetConnection();
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@StatusName", status.StatusName);
                parameters.Add("CompanyId", status.CompanyId);
                parameters.Add("@StatusCode", status.StatusCode);
                parameters.Add("StatusName", status.StatusName);
                parameters.Add("@CreatedBy", status.CreatedBy);
                parameters.Add("@IsActive", status.IsActive);
                parameters.Add("@CreatedOn", status.CreatedOn);
               // parameters.Add("@UpdatedOn", status.UpdatedOn);

                var sql = "INSERT INTO StatusMaster (StatusName, CompanyId, StatusCode, CreatedBy, IsActive, CreatedOn) " +
                          "VALUES (@StatusName, @CompanyId, @StatusCode, @CreatedBy, @IsActive, @CreatedOn); " +
                          "SELECT CAST(SCOPE_IDENTITY() as int);";

                var newId = await connection.ExecuteScalarAsync<int>(sql, parameters);
                return newId;

            }
            catch (Exception ex)
            {
                // Log the exception (you can use any logging framework)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }

        public async Task<IEnumerable<StatusMasterModel>> GetAllStatusesAsync(int companyId)
        {
            using var connection = DbContextHelper.GetConnection();
            try
            {
                var sql = "SELECT * FROM StatusMaster WHERE CompanyId = @CompanyId";
                var statuses = await connection.QueryAsync<StatusMasterModel>(sql, new { CompanyId = companyId });
                return statuses;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use any logging framework)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }
    }
}
