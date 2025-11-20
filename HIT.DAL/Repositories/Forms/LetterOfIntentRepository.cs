using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class LetterOfIntentRepository : BaseRepository, ILetterOfIntentRepository
    {
        public async Task<LetterOfIntent> GetLetterOfIntentById(int LOIId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"SELECT * FROM LetterOfIntent WHERE LOIId = @LOIId AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<LetterOfIntent>(
                    sql, new { LOIId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] LetterOfIntentRepository.GetLetterOfIntentById failed: " + ex.Message);
                throw;
            }
        }

        public async Task<List<LetterOfIntent>> GetAllLetterOfIntent(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"SELECT * FROM LetterOfIntent WHERE CompanyId = @CompanyId";
                var result = await connection.QueryAsync<LetterOfIntent>(
                    sql, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] LetterOfIntentRepository.GetAllLetterOfIntent failed: " + ex.Message);
                throw;
            }
        }

        public async Task<int> CreateLetterOfIntentAsync(LetterOfIntent letterOfIntent)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CandidateName", letterOfIntent.CandidateName);
                parameters.Add("@FatherName", letterOfIntent.FatherName);
                parameters.Add("@Address", letterOfIntent.Address);
                parameters.Add("@Email", letterOfIntent.Email);
                parameters.Add("@Phone", letterOfIntent.Phone);
                parameters.Add("@Position", letterOfIntent.Position);
                parameters.Add("@Department", letterOfIntent.Department);
                parameters.Add("@DateOfJoining", letterOfIntent.DateOfJoining);
                parameters.Add("@Location", letterOfIntent.Location);
                parameters.Add("@Stipend", letterOfIntent.Stipend);
                parameters.Add("@Salary", letterOfIntent.Salary);
                parameters.Add("@Duration", letterOfIntent.Duration);
                parameters.Add("@IssueDate", letterOfIntent.IssueDate);
                parameters.Add("@CompanyId", letterOfIntent.CompanyId);
                parameters.Add("@CompanyName", letterOfIntent.CompanyName);
                parameters.Add("@CompanyAddress", letterOfIntent.CompanyAddress);
                parameters.Add("@TermsAndConditions", letterOfIntent.TermsAndConditions);
                parameters.Add("@AuthorizedSignatory", letterOfIntent.AuthorizedSignatory);
                parameters.Add("@IsAccepted", letterOfIntent.IsAccepted);
                parameters.Add("@AcceptedDate", letterOfIntent.AcceptedDate);

                string sql = @"
                    INSERT INTO LetterOfIntent
                    (CandidateName, FatherName, Address, Email, Phone, Position, Department,
                     DateOfJoining, Location, Stipend, Salary, Duration, IssueDate, CompanyId,
                     CompanyName, CompanyAddress, TermsAndConditions, AuthorizedSignatory,
                     IsAccepted, AcceptedDate)
                    VALUES
                    (@CandidateName, @FatherName, @Address, @Email, @Phone, @Position, @Department,
                     @DateOfJoining, @Location, @Stipend, @Salary, @Duration, @IssueDate, @CompanyId,
                     @CompanyName, @CompanyAddress, @TermsAndConditions, @AuthorizedSignatory,
                     @IsAccepted, @AcceptedDate);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] LetterOfIntentRepository.CreateLetterOfIntentAsync failed: " + ex.Message);
                throw;
            }
        }
    }
}
