using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Dapper;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class LetterMasterRepository : ILetterMasterRepository
    {
        private readonly IDbConnection _db;

        public LetterMasterRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<List<LetterMaster>> GetAllAsync(int companyId)
        {
            var sql = "SELECT * FROM LetterMaster WHERE CompanyId=@CompanyId ORDER BY IssueDate DESC";
            var result = await _db.QueryAsync<LetterMaster>(sql, new { CompanyId = companyId });
            return result.AsList();
        }

        public async Task<LetterMaster?> GetByIdAsync(int id, int companyId)
        {
            var sql = "SELECT * FROM LetterMaster WHERE LetterId=@Id AND CompanyId=@CompanyId";
            return await _db.QueryFirstOrDefaultAsync<LetterMaster>(sql, new { Id = id, CompanyId = companyId });
        }

        public async Task<LetterMaster> AddAsync(LetterMaster entity, IDbTransaction? transaction = null)
        {
            var sql = @"
                INSERT INTO LetterMaster
                (LetterType, EmployeeId, CandidateName, IssuedBy, IssueDate, PdfUrl, Description, Reason, CustomFieldsJson, CompanyId)
                VALUES
                (@LetterType, @EmployeeId, @CandidateName, @IssuedBy, @IssueDate, @PdfUrl, @Description, @Reason, @CustomFieldsJson, @CompanyId);
                SELECT CAST(SCOPE_IDENTITY() AS int);
            ";
            entity.LetterId = await _db.ExecuteScalarAsync<int>(sql, entity, transaction: transaction);
            return entity;
        }

        public async Task<LetterMaster?> UpdateAsync(LetterMaster entity, IDbTransaction? transaction = null)
        {
            var sql = @"
                UPDATE LetterMaster
                SET LetterType=@LetterType,
                    EmployeeId=@EmployeeId,
                    CandidateName=@CandidateName,
                    PdfUrl=@PdfUrl,
                    Description=@Description,
                    Reason=@Reason,
                    CustomFieldsJson=@CustomFieldsJson
                WHERE LetterId=@LetterId AND CompanyId=@CompanyId
            ";
            var rows = await _db.ExecuteAsync(sql, entity, transaction: transaction);
            return rows > 0 ? entity : null;
        }

        public async Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null)
        {
            var sql = "DELETE FROM LetterMaster WHERE LetterId=@Id AND CompanyId=@CompanyId";
            var rows = await _db.ExecuteAsync(sql, new { Id = id, CompanyId = companyId }, transaction: transaction);
            return rows > 0;
        }

        public async Task<List<LetterMaster>> GetByFiltersAsync(int companyId, string? letterType, int? month, string? searchText)
        {
            var sql = "SELECT * FROM LetterMaster WHERE CompanyId=@CompanyId";
            var parameters = new DynamicParameters();
            parameters.Add("CompanyId", companyId);

            if (!string.IsNullOrEmpty(letterType))
            {
                sql += " AND LetterType=@LetterType";
                parameters.Add("LetterType", letterType);
            }

            if (month.HasValue)
            {
                sql += " AND MONTH(IssueDate)=@Month";
                parameters.Add("Month", month.Value);
            }

            if (!string.IsNullOrEmpty(searchText))
            {
                sql += @" AND (LOWER(CandidateName) LIKE '%' + @Search + '%' 
                             OR LOWER(Description) LIKE '%' + @Search + '%' 
                             OR LOWER(Reason) LIKE '%' + @Search + '%')";
                parameters.Add("Search", searchText.ToLower());
            }

            sql += " ORDER BY IssueDate DESC";

            var result = await _db.QueryAsync<LetterMaster>(sql, parameters);
            return result.AsList();
        }
    }
}
