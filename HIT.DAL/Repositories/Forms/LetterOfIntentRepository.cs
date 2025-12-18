using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class LetterOfIntentRepository : ILetterOfIntentRepository
    {
        private readonly IDbConnection _db;

        public LetterOfIntentRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<LetterOfIntent> AddAsync(
    LetterOfIntent entity,
    IDbTransaction? transaction = null)
        {
            var sql = @"
    INSERT INTO LetterOfIntent
    (
        CandidateName, FatherName, Address, Email, Phone,
        Position, Department, ProposedJoiningDate, Location,
        ProposedSalary, Stipend, Duration,
        CompanyId, PdfUrl,
        IssueDate, IsAccepted, AcceptedDate,
        CreatedBy, CreatedOn, UpdatedBy, UpdatedOn
    )
    OUTPUT INSERTED.LOIId
    VALUES
    (
        @CandidateName, @FatherName, @Address, @Email, @Phone,
        @Position, @Department, @ProposedJoiningDate, @Location,
        @ProposedSalary, @Stipend, @Duration,
        @CompanyId, @PdfUrl,
        @IssueDate, @IsAccepted, @AcceptedDate,
        @CreatedBy, @CreatedOn, @UpdatedBy, @UpdatedOn
    );";

            entity.LOIId = await _db.ExecuteScalarAsync<int>(
                sql, entity, transaction);

            return entity;
        }

        public async Task<LetterOfIntent?> GetByIdAsync(int id, int companyId)
        {
            var sql = "SELECT * FROM LetterOfIntent WHERE LOIId = @Id AND CompanyId = @CompanyId";
            return await _db.QueryFirstOrDefaultAsync<LetterOfIntent>(sql, new { Id = id, CompanyId = companyId });
        }

        public async Task<List<LetterOfIntent>> GetAllAsync(int companyId)
        {
            var sql = @"
        SELECT *
        FROM LetterOfIntent
        WHERE CompanyId = @CompanyId
        ORDER BY IssueDate DESC";

            var result = await _db.QueryAsync<LetterOfIntent>(
                sql, new { CompanyId = companyId });

            return result.AsList();
        }

        public async Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null)
        {
            var sql = "DELETE FROM LetterOfIntent WHERE LOIId  = @Id AND CompanyId = @CompanyId";
            var rows = await _db.ExecuteAsync(sql, new { Id = id, CompanyId = companyId }, transaction: transaction);
            return rows > 0;
        }

        public async Task<bool> AcceptAsync(
    int loiId,
    int companyId,
    int updatedBy,
    DateTime acceptedDate,
    IDbTransaction transaction)
        {
            var sql = @"
        UPDATE LetterOfIntent
        SET
            IsAccepted = 1,
            AcceptedDate = @AcceptedDate,
            UpdatedBy = @UpdatedBy,
            UpdatedOn = @UpdatedOn
        WHERE
            LOIId = @LOIId
            AND CompanyId = @CompanyId
            AND IsAccepted = 0";

            var rows = await _db.ExecuteAsync(sql, new
            {
                LOIId = loiId,
                CompanyId = companyId,
                AcceptedDate = acceptedDate,
                UpdatedBy = updatedBy,
                UpdatedOn = DateTime.UtcNow
            }, transaction);

            return rows > 0;
        }
    }
}
