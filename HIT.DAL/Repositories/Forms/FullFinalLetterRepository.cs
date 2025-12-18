using Dapper;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.FullFinalLetterModel;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class FullFinalLetterRepository : IFullFinalLetterRepository
    {
        private readonly IDbConnection _db;

        public FullFinalLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        // ✅ CREATE Full & Final Settlement Letter
        public async Task<FullFinalLetter> AddAsync(
            FullFinalLetter entity,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
INSERT INTO FullFinalLetter
(
    EmployeeId,
    EmployeeName,
    Email,
    Department,
    Designation,
    DateOfJoining,
    LastWorkingDay,
    GrossSalary,
    Deductions,
    PaymentDate,
    Remarks,
    IssueDate,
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
    @GrossSalary,
    @Deductions,
    @PaymentDate,
    @Remarks,
    @IssueDate,
    @PdfUrl,
    @CompanyId,
    @CreatedBy,
    @CreatedOn
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

            entity.FullFinalId = await _db.ExecuteScalarAsync<int>(
                sql, entity, transaction);

            return entity;
        }

        // ✅ GET BY ID
        public async Task<FullFinalLetter?> GetByIdAsync(int id, int companyId)
        {
            const string sql = @"
SELECT *
FROM FullFinalLetter
WHERE FullFinalId = @FullFinalId
  AND CompanyId = @CompanyId;
";

            return await _db.QueryFirstOrDefaultAsync<FullFinalLetter>(
                sql,
                new { FullFinalId = id, CompanyId = companyId });
        }

        // ✅ GET ALL
        public async Task<List<FullFinalLetter>> GetAllAsync(int companyId)
        {
            const string sql = @"
SELECT *
FROM FullFinalLetter
WHERE CompanyId = @CompanyId;
";

            var list = await _db.QueryAsync<FullFinalLetter>(
                sql,
                new { CompanyId = companyId });

            return list.AsList();
        }

        // ✅ DELETE
        public async Task<bool> DeleteAsync(
            int id,
            int companyId,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
DELETE FROM FullFinalLetter
WHERE FullFinalId = @FullFinalId
  AND CompanyId = @CompanyId;
";

            var rows = await _db.ExecuteAsync(
                sql,
                new { FullFinalId = id, CompanyId = companyId },
                transaction);

            return rows > 0;
        }
    }
}
