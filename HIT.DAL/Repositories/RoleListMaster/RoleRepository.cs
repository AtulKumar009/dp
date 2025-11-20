using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.RoleListMaster
{
    public class RoleRepository : IRoleRepository
    {
        public async Task<int> CreateRoleAsync(RoleList model)
        {



            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RoleName", model.RoleName);
                parameters.Add("@CompanyId", model.CompanyId);
                parameters.Add("@Description", model.Description);
                parameters.Add("@CreatedBy", model.CreatedBy);

                var sql = @"
INSERT INTO RoleList (RoleName, CompanyId, Description, CreatedBy)
VALUES (@RoleName, @CompanyId, @Description, @CreatedBy);
SELECT CAST(SCOPE_IDENTITY() as int);";

                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {

                throw new Exception("Error while creating Role", ex);
            }
        }

        public async Task<IEnumerable<RoleList>> GetAllRolesAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM RoleList WHERE CompanyId = @CompanyId";

                return await connection.QueryAsync<RoleList>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching Roles", ex);
            }
        }
    }
}
