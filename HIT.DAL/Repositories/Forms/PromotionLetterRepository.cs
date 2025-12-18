using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.PromotionLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class PromotionLetterRepository : IPromotionLetterRepository
    {
        private readonly IDbConnection _db;

        public PromotionLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        // ✅ CREATE Promotion Letter
        public async Task<PromotionLetter> AddAsync(
            PromotionLetter entity,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
INSERT INTO PromotionLetter
(
    EmployeeId,
    EmployeeName,
    Email,
    Department,
    CurrentDesignation,
    NewDesignation,
    CurrentSalary,
    NewSalary,
    EffectiveFrom,
    IssueDate,
    Reason,
    TermsAndConditions,
    PdfUrl,
    CompanyId,
    CreatedBy,
    CreatedOn
)
VALUES
(
    @EmployeeId,
    @EmployeeName,
    @Email,
    @Department,
    @CurrentDesignation,
    @NewDesignation,
    @CurrentSalary,
    @NewSalary,
    @EffectiveFrom,
    @IssueDate,
    @Reason,
    @TermsAndConditions,
    @PdfUrl,
    @CompanyId,
    @CreatedBy,
    @CreatedOn
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

            entity.PromotionId = await _db.ExecuteScalarAsync<int>(
                sql, entity, transaction);

            return entity;
        }

        // ✅ GET BY ID
        public async Task<PromotionLetter?> GetByIdAsync(int id, int companyId)
        {
            const string sql = @"
SELECT *
FROM PromotionLetter
WHERE PromotionId = @PromotionId
  AND CompanyId = @CompanyId;
";

            var promotion = await _db.QueryFirstOrDefaultAsync<PromotionLetter>(
                sql,
                new { PromotionId = id, CompanyId = companyId });

            if (promotion == null)
                return null;


            return promotion;
        }

        // ✅ GET ALL (with Salary Components)
        public async Task<List<PromotionLetter>> GetAllAsync(int companyId)
        {
            const string sql = @"
SELECT *
FROM PromotionLetter
WHERE CompanyId = @CompanyId;
";

            var letters = (await _db.QueryAsync<PromotionLetter>(
                sql,
                new { CompanyId = companyId }))
                .AsList();

            if (!letters.Any())
                return letters;

            return letters;
        }

        // ✅ DELETE Appointment Letter (CASCADE handles salary)
        public async Task<bool> DeleteAsync(
            int id,
            int companyId,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
DELETE FROM PromotionLetter
WHERE PromotionId = @PromotionId
  AND CompanyId = @CompanyId;
";

            var rows = await _db.ExecuteAsync(
                sql,
                new { PromotionId = id, CompanyId = companyId },
                transaction);

            return rows > 0;
        }
    }
}
