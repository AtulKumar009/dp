using Dapper;
using HIT.DAL.Interfaces.Forms;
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
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public ConfirmationLetterRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<ConfirmationLetter?> GetConfirmationLetterByIdAsync(int confirmationId, int companyId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"SELECT * 
                                  FROM ConfirmationLetters
                                  WHERE ConfirmationId = @ConfirmationId AND CompanyId = @CompanyId";

                    return await connection.QueryFirstOrDefaultAsync<ConfirmationLetter>(
                        query, new { ConfirmationId = confirmationId, CompanyId = companyId });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetConfirmationLetterByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ConfirmationLetter>> GetAllConfirmationLettersAsync(int companyId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"SELECT * 
                                  FROM ConfirmationLetters
                                  WHERE CompanyId = @CompanyId";

                    var result = await connection.QueryAsync<ConfirmationLetter>(query, new { CompanyId = companyId });
                    return result.AsList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllConfirmationLettersAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreateConfirmationLetterAsync(ConfirmationLetter confirmationLetter)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"INSERT INTO ConfirmationLetters
                                  (
                                    EmployeeId, EmployeeName, Designation, Department, DateOfJoining, ConfirmationDate, 
                                    EmploymentType, Remarks, IssuedDate, AuthorizedBy, CompanyId, CompanyName,
                                    CreatedBy, CreatedOn, UpdatedBy, UpdatedOn
                                  )
                                  VALUES
                                  (
                                    @EmployeeId, @EmployeeName, @Designation, @Department, @DateOfJoining, @ConfirmationDate, 
                                    @EmploymentType, @Remarks, @IssuedDate, @AuthorizedBy, @CompanyId, @CompanyName,
                                    @CreatedBy, @CreatedOn, @UpdatedBy, @UpdatedOn
                                  );
                                  SELECT CAST(SCOPE_IDENTITY() as int);";

                    var id = await connection.ExecuteScalarAsync<int>(query, confirmationLetter);
                    return id;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CreateConfirmationLetterAsync failed: {ex.Message}");
                throw;
            }
        }
    }
}
