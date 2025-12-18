using Dapper;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class OfferLetterRepository : IOfferLetterRepository
    {
        private readonly IDbConnection _db;

        public OfferLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<OfferLetter> AddAsync(OfferLetter entity, IDbTransaction? transaction = null)
        {
            var sql = @"
        INSERT INTO OfferLetter
        (
            CandidateName,Email, Phone, Address, DateOfJoining, IssuedDate,
            CompanyId, JobTitle, EmploymentType, Salary, Duration, Department,
            CustomFieldsJson, PdfUrl, CreatedBy, CreatedOn
        )
        VALUES
        (
            @CandidateName,@Email, @Phone, @Address, @DateOfJoining, @IssuedDate,
            @CompanyId, @JobTitle, @EmploymentType, @Salary, @Duration, @Department,
            @CustomFieldsJson, @PdfUrl, @CreatedBy, @CreatedOn
        );
        SELECT CAST(SCOPE_IDENTITY() as int);
    ";

            entity.OfferId = await _db.ExecuteScalarAsync<int>(sql, entity, transaction: transaction);
            return entity;
        }

        public async Task<OfferLetter?> GetByIdAsync(int id, int companyId)
        {
            var sql = "SELECT * FROM OfferLetter WHERE OfferId = @Id AND CompanyId = @CompanyId";
            return await _db.QueryFirstOrDefaultAsync<OfferLetter>(sql, new { Id = id, CompanyId = companyId });
        }

        public async Task<List<OfferLetter>> GetAllAsync(int companyId)
        {
            var sql = "SELECT * FROM OfferLetter WHERE CompanyId = @CompanyId ORDER BY IssuedDate DESC";
            var result = await _db.QueryAsync<OfferLetter>(sql, new { CompanyId = companyId });
            return result.AsList();
        }

        public async Task<OfferLetter?> UpdateAsync(OfferLetter entity, IDbTransaction? transaction = null)
        {
            var sql = @"
                UPDATE OfferLetter
                SET CandidateName = @CandidateName,
                    Email = @Email, 
                    Phone = @Phone,
                    Address = @Address,
                    DateOfJoining = @DateOfJoining,
                    IssuedDate = @IssuedDate,
                    JobTitle = @JobTitle,
                    EmploymentType = @EmploymentType,
                    Salary = @Salary,
                    Duration = @Duration,
                    Department = @Department,
                    CustomFieldsJson = @CustomFieldsJson,
                    PdfUrl = @PdfUrl,
                    UpdatedBy = @UpdatedBy,
                    UpdatedOn = @UpdatedOn
                WHERE OfferId = @OfferId AND CompanyId = @CompanyId
            ";
            var rows = await _db.ExecuteAsync(sql, entity, transaction: transaction);
            return rows > 0 ? entity : null;
        }

        public async Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null)
        {
            var sql = "DELETE FROM OfferLetter WHERE OfferId = @Id AND CompanyId = @CompanyId";
            var rows = await _db.ExecuteAsync(sql, new { Id = id, CompanyId = companyId }, transaction: transaction);
            return rows > 0;
        }
    }
}
