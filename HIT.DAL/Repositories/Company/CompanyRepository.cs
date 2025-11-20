using HIT.DAL.Interfaces.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.Company;
using HIT.DAL.db;
using Dapper;

namespace HIT.DAL.Repositories.Company
{
    public class CompanyRepository : ICompanyRepository
    {

        public async Task<int> CreateCompanyAsync(CompanyMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                await connection.OpenAsync();

                using var transaction = connection.BeginTransaction();
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@CompanyName", model.CompanyName);
                    parameters.Add("@CompanyCode", model.CompanyCode);
                    parameters.Add("@CreatedBy", model.CreatedBy);  // This holds UserId
                    parameters.Add("@CreatedAt", model.CreatedAt);
                    parameters.Add("@UserId", model.CreatedBy);      // Reusing CreatedBy as UserId

                    var sql = @"
            DECLARE @CompanyId INT;

            INSERT INTO CompanyMasters (CompanyName, CompanyCode, CreatedBy, CreatedAt)
            VALUES (@CompanyName, @CompanyCode, @CreatedBy, @CreatedAt);

            SET @CompanyId = SCOPE_IDENTITY();

            UPDATE Users
            SET CompanyId = @CompanyId
            WHERE UserId = @UserId;

            SELECT @CompanyId;
            ";

                    var newId = await connection.QuerySingleAsync<int>(
                        sql, parameters, transaction: transaction
                    );

                    transaction.Commit();
                    return newId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the company.", ex);
            }
        }

        public async Task<IEnumerable<CompanyMaster>> GetAllCompaniesAsync()
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "SELECT * FROM CompanyMasters";
                return await connection.QueryAsync<CompanyMaster>(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving companies.", ex);
            }
        }

        public async Task<CompanyMaster?> GetCompanyByIdAsync(int id)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "SELECT * FROM CompanyMasters WHERE CompanyId = @Id";
                return await connection.QuerySingleOrDefaultAsync<CompanyMaster>(sql, new { Id = id });
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the company with ID {id}.", ex);
            }
        }
    }
}
