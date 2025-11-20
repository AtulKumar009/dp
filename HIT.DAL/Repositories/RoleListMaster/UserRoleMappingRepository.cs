using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.RoleListMaster
{
    public  class UserRoleMappingRepository :IUserRoleMappingRepository
    {

        public async Task<int> CreateUserRoleMappingAsync(UserRoleMapping userRoleMapping)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@userId", userRoleMapping.UserId);
                parameters.Add("@userName", userRoleMapping.UserName);
                parameters.Add("@roleId", userRoleMapping.RoleId);
                parameters.Add("@RoleName", userRoleMapping.RoleName);
                parameters.Add("@CompanyId", userRoleMapping.CompanyId);
                parameters.Add("@AssignedAt", userRoleMapping.AssignedAt);
                parameters.Add("@AssignedBy", userRoleMapping.AssignedBy);
                var sql=@"INSERT INTO UserRoleMapping (UserId, UserName, RoleId, RoleName, CompanyId, AssignedAt, AssignedBy)
                          VALUES (@userId, @userName, @roleId, @RoleName, @CompanyId, @AssignedAt, @AssignedBy);
                          SELECT CAST(SCOPE_IDENTITY() as int)";
                var newId = await connection.QuerySingleAsync<int>(sql, parameters);

                return newId;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the user role mapping.", ex);
            }

        }

        public async Task<IEnumerable<UserRoleMapping>> GetAllUserRoleMappingsAsync()
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM UserRoleMappings";
                var userRoleMappings = await connection.QueryAsync<UserRoleMapping>(sql);
                return userRoleMappings;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving user role mappings.", ex);
            }
        }
    }
}
