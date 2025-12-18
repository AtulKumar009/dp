using Dapper;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class PayslipTemplateRepository : IPayslipTemplateRepository
    {
        private readonly IDbConnection _db;

        public PayslipTemplateRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<PayslipTemplate> CreateAsync(PayslipTemplate entity)
        {
            if (_db.State != ConnectionState.Open)
                _db.Open();   // 🔥 REQUIRED

            using var transaction = _db.BeginTransaction();

            try
            {
                // If default → unset existing default for same company
                if (entity.IsDefault)
                {
                    await _db.ExecuteAsync(
                        @"UPDATE PayslipTemplates 
                  SET IsDefault = 0 
                  WHERE CompanyId = @CompanyId",
                        new { entity.CompanyId },
                        transaction
                    );
                }

                var sql = @"
            INSERT INTO PayslipTemplates (Name, IsDefault, CompanyId)
            VALUES (@Name, @IsDefault, @CompanyId);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

                var id = await _db.ExecuteScalarAsync<int>(
                    sql,
                    entity,
                    transaction
                );

                entity.TemplateId = id;

                transaction.Commit();
                return entity;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<List<PayslipTemplate>> GetAllAsync(int companyId)
        {
            var sql = @"
                SELECT 
    TemplateId,
    Name,
    IsDefault,
    CompanyId,
    ConfigJson
FROM PayslipTemplates
WHERE CompanyId = @CompanyId
ORDER BY IsDefault DESC
            ";

            var result = await _db.QueryAsync<PayslipTemplate>(sql, new { CompanyId = companyId });
            return result.ToList();
        }

        public async Task<PayslipTemplate?> GetByIdAsync(int templateId, int companyId)
        {
            var sql = @"
                SELECT 
    TemplateId,
    Name,
    IsDefault,
    CompanyId,
    ConfigJson
FROM PayslipTemplates
WHERE TemplateId = @TemplateId
  AND CompanyId = @CompanyId
            ";

            return await _db.QueryFirstOrDefaultAsync<PayslipTemplate>(
                sql,
                new { TemplateId = templateId, CompanyId = companyId }
            );
        }

        public async Task SetDefaultAsync(int templateId, int companyId)
        {
            if (_db.State != ConnectionState.Open)
                _db.Open();   // 🔥 REQUIRED

            using var transaction = _db.BeginTransaction();

            try
            {
                await _db.ExecuteAsync(
                    @"UPDATE PayslipTemplates 
              SET IsDefault = 0 
              WHERE CompanyId = @CompanyId",
                    new { CompanyId = companyId },
                    transaction
                );

                await _db.ExecuteAsync(
                    @"UPDATE PayslipTemplates 
              SET IsDefault = 1 
              WHERE TemplateId = @TemplateId AND CompanyId = @CompanyId",
                    new { TemplateId = templateId, CompanyId = companyId },
                    transaction
                );

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task UpdateConfigAsync(int templateId, int companyId, string configJson)
        {
            var sql = @"
UPDATE PayslipTemplates
SET ConfigJson = @ConfigJson
WHERE TemplateId = @TemplateId
  AND CompanyId = @CompanyId
";

            await _db.ExecuteAsync(sql, new
            {
                TemplateId = templateId,
                CompanyId = companyId,
                ConfigJson = configJson
            });
        }
    }
}