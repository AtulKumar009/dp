using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.FieldMasterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class FieldMasterRepository : BaseRepository, IFieldMasterRepository
    {
        public async Task<int> CreateFieldMasterAsync(FieldMaster fieldMaster)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    INSERT INTO FieldMaster
                        (FieldName, FieldType, IsRequired, Placeholder, CreatedBy, CreatedOn, CompanyId)
                    OUTPUT INSERTED.FieldId
                    VALUES
                        (@FieldName, @FieldType, @IsRequired, @Placeholder, @CreatedBy, @CreatedOn, @CompanyId)
                ";

                return await connection.ExecuteScalarAsync<int>(sql, fieldMaster);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] FieldMasterRepository.CreateFieldMasterAsync: " + ex.Message);
                throw;
            }
        }

        public async Task<FieldMaster?> GetFieldMasterByIdAsync(int fieldId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * 
                    FROM FieldMaster 
                    WHERE FieldId = @FieldId AND CompanyId = @CompanyId AND IsActive = 1
                ";
                return await connection.QueryFirstOrDefaultAsync<FieldMaster>(sql, new { FieldId = fieldId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] FieldMasterRepository.GetFieldMasterByIdAsync: " + ex.Message);
                throw;
            }
        }

        public async Task<List<FieldMaster>> GetAllFieldMastersAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * 
                    FROM FieldMaster 
                    WHERE CompanyId = @CompanyId AND IsActive = 1
                    ORDER BY CreatedOn DESC
                ";
                var result = await connection.QueryAsync<FieldMaster>(sql, new { CompanyId = companyId });
                return result.AsList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] FieldMasterRepository.GetAllFieldMastersAsync: " + ex.Message);
                throw;
            }
        }
    }
}
