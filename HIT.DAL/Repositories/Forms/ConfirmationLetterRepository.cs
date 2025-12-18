using Dapper;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class ConfirmationLetterRepository : IConfirmationLetterRepository
    {
        private readonly IDbConnection _db;

        public ConfirmationLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        // ✅ CREATE 
        public async Task<ConfirmationLetter> AddAsync(
            ConfirmationLetter entity,
            IDbTransaction? transaction = null)
        {
            const string confirmationSql = @"
INSERT INTO ConfirmationLetter
(
    EmployeeId,
    EmployeeName,
    Email,
    Designation,
    DateOfJoining,
    ConfirmationDate,
    EmploymentType,
    Remarks,
    AuthorizedBy,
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
    @DateOfJoining,
    @ConfirmationDate,
    @EmploymentType,
    @Remarks,
    @AuthorizedBy,
    @PdfUrl,
    @CompanyId,
    @CreatedBy,
    @CreatedOn
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

            entity.ConfirmationId = await _db.ExecuteScalarAsync<int>(
                confirmationSql, entity, transaction);

            return entity;
        }

        // ✅ GET BY ID 
        public async Task<ConfirmationLetter?> GetByIdAsync(int id, int companyId)
        {
            const string confirmationSql = @"
SELECT *
FROM ConfirmationLetter
WHERE ConfirmationId = @ConfirmationId
  AND CompanyId = @CompanyId;
";

            var confirmation = await _db.QueryFirstOrDefaultAsync<ConfirmationLetter>(
                confirmationSql,
                new { ConfirmationId = id, CompanyId = companyId });

            if (confirmation == null)
                return null;

            
            return confirmation;
        }

        // ✅ GET ALL
        public async Task<List<ConfirmationLetter>> GetAllAsync(int companyId)
        {
            const string confirmationSql = @"
SELECT *
FROM ConfirmationLetter
WHERE CompanyId = @CompanyId;
";

            var letters = (await _db.QueryAsync<ConfirmationLetter>(
                confirmationSql,
                new { CompanyId = companyId }))
                .AsList();

            if (!letters.Any())
                return letters;

            

            return letters;
        }

        // ✅ DELETE 
        public async Task<bool> DeleteAsync(
            int id,
            int companyId,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
DELETE FROM ConfirmationLetter
WHERE ConfirmationId = @ConfirmationId
  AND CompanyId = @CompanyId;
";

            var rows = await _db.ExecuteAsync(
                sql,
                new { ConfirmationId = id, CompanyId = companyId },
                transaction);

            return rows > 0;
        }
    }
}
