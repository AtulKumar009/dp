using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Dapper;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class LetterTypeRepository : ILetterTypeRepository
    {
        private readonly IDbConnection _db;

        public LetterTypeRepository(IDbConnection db) { _db = db; }

        public async Task<List<LetterTypeMaster>> GetAllAsync(int companyId)
        {
            var sql = "SELECT * FROM LetterTypeMaster WHERE CompanyId=@CompanyId ORDER BY LetterTypeId DESC";
            var result = await _db.QueryAsync<LetterTypeMaster>(sql, new { CompanyId = companyId });
            return result.AsList();
        }

        public async Task<LetterTypeMaster?> GetByIdAsync(
    int id,
    int companyId,
    IDbTransaction? transaction = null)
        {
            var sql = "SELECT * FROM LetterTypeMaster WHERE LetterTypeId=@Id AND CompanyId=@CompanyId";
            return await _db.QueryFirstOrDefaultAsync<LetterTypeMaster>(
        sql,
        new { id, companyId },
        transaction: transaction
    );
        }

        public async Task<LetterTypeMaster> AddAsync(LetterTypeMaster entity, IDbTransaction? transaction = null)
        {
            var sql = @"INSERT INTO LetterTypeMaster (LetterType, Description, CompanyId)
                        VALUES (@LetterType, @Description, @CompanyId);
                        SELECT CAST(SCOPE_IDENTITY() AS int)";
            entity.LetterTypeId = await _db.ExecuteScalarAsync<int>(sql, entity, transaction: transaction);
            return entity;
        }

        public async Task<LetterTypeMaster?> UpdateAsync(LetterTypeMaster entity, IDbTransaction? transaction = null)
        {
            var sql = @"UPDATE LetterTypeMaster
                        SET LetterType=@LetterType, Description=@Description
                        WHERE LetterTypeId=@LetterTypeId AND CompanyId=@CompanyId";
            var rows = await _db.ExecuteAsync(sql, entity, transaction: transaction);
            return rows > 0 ? entity : null;
        }

        public async Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null)
        {
            var sql = "DELETE FROM LetterTypeMaster WHERE LetterTypeId=@Id AND CompanyId=@CompanyId";
            var rows = await _db.ExecuteAsync(sql, new { Id = id, CompanyId = companyId }, transaction: transaction);
            return rows > 0;
        }

        public async Task<LetterTypeMaster?> GetByNameAsync(string letterType, int companyId, IDbTransaction? transaction = null)
        {
            var sql = "SELECT * FROM LetterTypeMaster WHERE LetterType=@LetterType AND CompanyId=@CompanyId";
            return await _db.QueryFirstOrDefaultAsync<LetterTypeMaster>(sql, new { LetterType = letterType, CompanyId = companyId }, transaction: transaction);
        }
    }
}
