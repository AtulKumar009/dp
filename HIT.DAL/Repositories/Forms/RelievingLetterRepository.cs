using Dapper;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.RelievingLetterModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class RelievingLetterRepository : IRelievingLetterRepository
    {
        private readonly IDbConnection _db;

        public RelievingLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        // ✅ CREATE Relieving Letter
        public async Task<RelievingLetter> AddAsync(
            RelievingLetter entity,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
INSERT INTO RelievingLetter
(
    EmployeeId,
    EmployeeName,
    Email,
    Department,
    Designation,
    DateOfJoining,
    LastWorkingDay,
    ReasonForLeaving,
    IssueDate,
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
    @Designation,
    @DateOfJoining,
    @LastWorkingDay,
    @ReasonForLeaving,
    @IssueDate,
    @TermsAndConditions,
    @PdfUrl,
    @CompanyId,
    @CreatedBy,
    @CreatedOn
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

            entity.RelievingId = await _db.ExecuteScalarAsync<int>(
                sql, entity, transaction);

            return entity;
        }

        // ✅ GET BY ID
        public async Task<RelievingLetter?> GetByIdAsync(int id, int companyId)
        {
            const string sql = @"
SELECT *
FROM RelievingLetter
WHERE RelievingId = @RelievingId
  AND CompanyId = @CompanyId;
";

            var relieving = await _db.QueryFirstOrDefaultAsync<RelievingLetter>(
                sql,
                new { RelievingId = id, CompanyId = companyId });

            if (relieving == null)
                return null;


            return relieving;
        }

        // ✅ GET ALL (with Salary Components)
        public async Task<List<RelievingLetter>> GetAllAsync(int companyId)
        {
            const string sql = @"
SELECT *
FROM RelievingLetter
WHERE CompanyId = @CompanyId;
";

            var letters = (await _db.QueryAsync<RelievingLetter>(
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
DELETE FROM RelievingLetter
WHERE RelievingId = @RelievingId
  AND CompanyId = @CompanyId;
";

            var rows = await _db.ExecuteAsync(
                sql,
                new { RelievingId = id, CompanyId = companyId },
                transaction);

            return rows > 0;
        }
    }
}
