using Dapper;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.ExperienceLetterModel;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class ExperienceLetterRepository : IExperienceLetterRepository
    {
        private readonly IDbConnection _db;

        public ExperienceLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        // ✅ CREATE
        public async Task<ExperienceLetter> AddAsync(
            ExperienceLetter entity,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
INSERT INTO ExperienceLetter
(
    EmployeeId,
    EmployeeName,
    Email,
    FatherName,
    Designation,
    Department,
    DateOfJoining,
    LastWorkingDay,
    Remarks,
    ClosingRemarks,
    FinalWish,
    IssueDate,
    AuthorizedPersonName,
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
    @FatherName,
    @Designation,
    @Department,
    @DateOfJoining,
    @LastWorkingDay,
    @Remarks,
    @ClosingRemarks,
    @FinalWish,
    @IssueDate,
    @AuthorizedPersonName,
    @PdfUrl,
    @CompanyId,
    @CreatedBy,
    @CreatedOn
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

            entity.ExperienceLetterId = await _db.ExecuteScalarAsync<int>(
                sql, entity, transaction);

            return entity;
        }

        // ✅ GET BY ID
        public async Task<ExperienceLetter?> GetByIdAsync(int id, int companyId)
        {
            const string sql = @"
SELECT *
FROM ExperienceLetter
WHERE ExperienceLetterId = @ExperienceLetterId
  AND CompanyId = @CompanyId;
";

            return await _db.QueryFirstOrDefaultAsync<ExperienceLetter>(
                sql,
                new { ExperienceLetterId = id, CompanyId = companyId });
        }

        // ✅ GET ALL
        public async Task<List<ExperienceLetter>> GetAllAsync(int companyId)
        {
            const string sql = @"
SELECT *
FROM ExperienceLetter
WHERE CompanyId = @CompanyId
ORDER BY ExperienceLetterId DESC;
";

            var result = await _db.QueryAsync<ExperienceLetter>(
                sql,
                new { CompanyId = companyId });

            return result.AsList();
        }

        // ✅ DELETE
        public async Task<bool> DeleteAsync(
            int id,
            int companyId,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
DELETE FROM ExperienceLetter
WHERE ExperienceLetterId = @ExperienceLetterId
  AND CompanyId = @CompanyId;
";

            var rows = await _db.ExecuteAsync(
                sql,
                new { ExperienceLetterId = id, CompanyId = companyId },
                transaction);

            return rows > 0;
        }
    }
}
