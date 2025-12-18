using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using HIT.DAL.Models.Forms.IncrementLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class IncrementLetterRepository : IIncrementLetterRepository
    {
        private readonly IDbConnection _db;

        public IncrementLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        // ✅ CREATE Increment Letter
        public async Task<IncrementLetter> AddAsync(
            IncrementLetter entity,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
INSERT INTO IncrementLetter
(
    EmployeeId,
    EmployeeName,
    Email,
    Designation,
    Department,
    CurrentSalary,
    IncrementAmount,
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
    @Designation,
    @Department,
    @CurrentSalary,
    @IncrementAmount,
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

            entity.IncrementId = await _db.ExecuteScalarAsync<int>(
                sql, entity, transaction);

            return entity;
        }

        // ✅ GET BY ID (with Salary Components)
        public async Task<IncrementLetter?> GetByIdAsync(int id, int companyId)
        {
            const string sql = @"
SELECT *
FROM IncrementLetter
WHERE IncrementId = @IncrementId
  AND CompanyId = @CompanyId;
";

            var increment = await _db.QueryFirstOrDefaultAsync<IncrementLetter>(
                sql,
                new { IncrementId = id, CompanyId = companyId });

            if (increment == null)
                return null;


            return increment;
        }

        // ✅ GET ALL (with Salary Components)
        public async Task<List<IncrementLetter>> GetAllAsync(int companyId)
        {
            const string sql = @"
SELECT *
FROM IncrementLetter
WHERE CompanyId = @CompanyId;
";

            var letters = (await _db.QueryAsync<IncrementLetter>(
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
DELETE FROM IncrementLetter
WHERE IncrementId = @IncrementId
  AND CompanyId = @CompanyId;
";

            var rows = await _db.ExecuteAsync(
                sql,
                new { IncrementId = id, CompanyId = companyId },
                transaction);

            return rows > 0;
        }
    }
}
