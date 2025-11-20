using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class OfferLetterRepository :BaseRepository, IOfferLetterRepository
    {
        public async Task<OfferLetter> GetOfferLetterById(int offerId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"SELECT * FROM OfferLetter WHERE OfferId = @offerId AND CompanyId = @companyId";

                return await connection.QueryFirstOrDefaultAsync<OfferLetter>(sql, new { offerId, companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] OfferLetterRepository.GetOfferLetterById failed: " + ex.Message);
                throw;
            }
        }

        public async Task<List<OfferLetter>> GetAllOfferLetterAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = "SELECT * FROM OfferLetter WHERE CompanyId = @companyId ORDER BY OfferId";

                var result = await connection.QueryAsync<OfferLetter>(sql, new { companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllOfferLetterAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<OfferLetter> CreateOfferLetterAsync(OfferLetter offerLetter)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var sql = @"
                INSERT INTO OfferLetter
                (CandidateName, Address, DateOfJoining, IssuedDate, CompanyId, JobTitle, EmploymentType, Salary, Duration, Department, TemplateId, CustomFieldsJson)
                VALUES
                (@CandidateName, @Address, @DateOfJoining, @IssuedDate, @CompanyId, @JobTitle, @EmploymentType, @Salary, @Duration, @Department, @TemplateId, @CustomFieldsJson);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

                var newId = await connection.ExecuteScalarAsync<int>(sql, offerLetter);
                offerLetter.OfferId = newId;

                return offerLetter;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateOfferLetterAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateOfferLetterAsync(OfferLetter offerLetter)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
                UPDATE OfferLetter
                SET
                    CandidateName = @CandidateName,
                    Address = @Address,
                    DateOfJoining = @DateOfJoining,
                    IssuedDate = @IssuedDate,
                    JobTitle = @JobTitle,
                    EmploymentType = @EmploymentType,
                    Salary = @Salary,
                    Duration = @Duration,
                    Department = @Department,
                    TemplateId = @TemplateId,
                    CustomFieldsJson = @CustomFieldsJson,
                    UpdatedBy = @UpdatedBy,
                    UpdatedOn = @UpdatedOn
                WHERE OfferId = @OfferId AND CompanyId = @CompanyId;
                ";

                var rowsAffected = await connection.ExecuteAsync(sql, offerLetter);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] OfferLetterRepository.UpdateOfferLetterAsync failed: " + ex.Message);
                throw;
            }
        }
    }
}
