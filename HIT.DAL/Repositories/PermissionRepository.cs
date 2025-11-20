using Dapper;
using HIT.DAL.Exceptions;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HIT.DAL.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly IDbConnection _db;
        private readonly ILogger<PermissionRepository> _logger;


        public PermissionRepository(IDbConnection db,
            ILogger<PermissionRepository> logger
            )
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<RolePermission>> GetPermissionsByEmployeeIdAsync(int employeeId, int companyId)
        {
            var sql = @"
        SELECT rp.*
        FROM EmployeeRoleMapping erm
        INNER JOIN RolePermission rp 
            ON rp.RoleId = erm.RoleId AND rp.CompanyId = erm.CompanyId
        WHERE erm.EmployeeId = @employeeId AND erm.CompanyId = @companyId";

            var result = await _db.QueryAsync<RolePermission>(sql, new { employeeId, companyId });
            return result.ToList();
        }
        public async Task<int> CreateRolePermissionAsync(RolePermission rolePermission)
        {
            try
            {
                var sql = @"
            INSERT INTO RolePermissions 
            (RoleId, ModuleId, CanView, CanCreate, CanEdit, CanDelete, CompanyId, CreatedBy, CreatedAt)
            VALUES 
            (@RoleId, @ModuleId, @CanView, @CanCreate, @CanEdit, @CanDelete, @CompanyId, @CreatedBy, @CreatedAt);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

                return await _db.ExecuteScalarAsync<int>(sql, rolePermission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to create role permission for RoleId {RoleId}, ModuleId {ModuleId}",
                    rolePermission.RoleId, rolePermission.ModuleId);

                throw new DataAccessException("Unable to create role permission. Please try again later.", ex);
            }
        }
        public async Task<bool> UpdateRolePermissionAsync(RolePermission rolePermission)
        {
            try
            {
                var sql = @"
            UPDATE RolePermissions SET 
                CanView     = @CanView,
                CanCreate   = @CanCreate,
                CanEdit     = @CanEdit,
                CanDelete   = @CanDelete,
                UpdatedBy   = @UpdatedBy,
                UpdatedAt = @UpdatedAt
            WHERE 
                RoleId = @RoleId 
                AND ModuleId = @ModuleId
                AND CompanyId = @CompanyId;
        ";

                return (await _db.ExecuteAsync(sql, rolePermission)) > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to update role permission for RoleId {RoleId}, ModuleId {ModuleId}",
                    rolePermission.RoleId, rolePermission.ModuleId);

                throw new DataAccessException("Unable to update role permission. Please try again later.", ex);
            }
        }
        public async Task<RolePermission?> GetRolePermissionAsync(int roleId, int moduleId, int companyId)
        {
            try
            {
                var sql = @"
            SELECT * 
            FROM RolePermissions
            WHERE RoleId = @roleId 
              AND ModuleId = @moduleId
              AND CompanyId = @companyId;
        ";

                return await _db.QueryFirstOrDefaultAsync<RolePermission>(sql, new { roleId, moduleId, companyId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to fetch role permission for RoleId {RoleId}, ModuleId {ModuleId}",
                    roleId, moduleId);

                throw new DataAccessException("Unable to fetch role permission.", ex);
            }
        }
        public async Task<List<RolePermission>> GetRolePermissionsByRoleIdAsync(int roleId, int companyId)
        {
            try
            {
                var sql = @"
           SELECT 
    rp.RolePermissionId,
    rp.RoleId,
    rp.ModuleId,
    m.ModuleName,
    rp.CanView,
    rp.CanCreate,
    rp.CanEdit,
    rp.CanDelete,
    rp.CompanyId,
    rp.CreatedBy,
    rp.CreatedAt
FROM RolePermissions rp
INNER JOIN Modules m ON m.ModuleId = rp.ModuleId
WHERE rp.RoleId = @roleId AND rp.CompanyId = @companyId;
        ";

                var result = await _db.QueryAsync<RolePermission>(sql, new { roleId, companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to fetch role permissions list for RoleId {RoleId}", roleId);

                throw new DataAccessException("Unable to fetch permissions list.", ex);
            }
        }

        // ---------------- CREATE ----------------
        public async Task<int> CreateAsync(Permission permission)
        {
            try
            {
                var sql = @"
                    INSERT INTO Permissions 
                    (AdminUserId, ModuleId, CanView, CanCreate, CanEdit, CanDelete, 
                     CompanyId, CreatedBy, CreatedAt)
                    VALUES 
                    (@AdminUserId, @ModuleId, @CanView, @CanCreate, @CanEdit, @CanDelete, 
                     @CompanyId, @CreatedBy, GETDATE());

                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                ";

                return await _db.ExecuteScalarAsync<int>(sql, permission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create permission for AdminUserId {AdminUserId}, ModuleId {ModuleId}",
                    permission.AdminUserId, permission.ModuleId);

                throw new DataAccessException("Unable to create permission record.", ex);
            }
        }

        // ---------------- UPDATE ----------------
        public async Task<bool> UpdateAsync(Permission permission)
        {
            try
            {
                var sql = @"
                    UPDATE Permissions SET 
                        CanView = @CanView,
                        CanCreate = @CanCreate,
                        CanEdit = @CanEdit,
                        CanDelete = @CanDelete,
                        UpdatedBy = @UpdatedBy,
                        UpdatedAt = GETDATE()
                    WHERE 
                        AdminUserId = @AdminUserId 
                        AND ModuleId = @ModuleId;
                ";

                return (await _db.ExecuteAsync(sql, permission)) > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update permission for AdminId {AdminUserId}, ModuleId {ModuleId}",
                    permission.AdminUserId, permission.ModuleId);

                throw new DataAccessException("Unable to update permission record.", ex);
            }
        }

        // ---------------- GET SINGLE ----------------
        public async Task<Permission?> GetByAdminIdAndModuleAsync(int adminUserId, int moduleId)
        {
            try
            {
                var sql = @"
                    SELECT * 
                    FROM Permissions 
                    WHERE AdminUserId = @adminUserId 
                      AND ModuleId = @moduleId;
                ";

                return await _db.QueryFirstOrDefaultAsync<Permission>(sql, new { adminUserId, moduleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to fetch permission for AdminUserId {AdminUserId}, ModuleId {ModuleId}",
                    adminUserId, moduleId);

                throw new DataAccessException("Unable to fetch permission record.", ex);
            }
        }

        // ---------------- GET ALL FOR ADMIN ----------------
        public async Task<List<Permission>> GetByAdminIdAsync(int adminUserId)
        {
            try
            {
                var sql = @"
                    SELECT 
                        pe.Id,
                        pe.ModuleId,
                        ISNULL(m.ModuleName, '') AS ModuleName,
                        pe.CompanyId,
                        pe.CanView,
                        pe.CanCreate,
                        pe.CanEdit,
                        pe.CanDelete,
                        pe.CreatedBy,
                        pe.UpdatedBy,
                        pe.AdminUserId
                    FROM Permissions pe
                    INNER JOIN Modules m ON m.ModuleId = pe.ModuleId
                    WHERE pe.AdminUserId = @adminUserId;
                ";

                var result = await _db.QueryAsync<Permission>(sql, new { adminUserId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch permissions list for AdminUserId {AdminUserId}", adminUserId);

                throw new DataAccessException("Unable to fetch permissions list.", ex);
            }
        }

    }
}
