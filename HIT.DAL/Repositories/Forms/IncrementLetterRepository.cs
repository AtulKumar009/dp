using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.IncrementLetterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class IncrementLetterRepository : IIncrementLetterRepository
    {
        public async Task<int> CreateIncrementLetterAsync(IncrementLetter incrementLetter)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeId", incrementLetter.EmployeeId);
                parameters.Add("@FullName", incrementLetter.FullName);
                parameters.Add("@Designation", incrementLetter.Designation);
                parameters.Add("@Department", incrementLetter.Department);
                parameters.Add("@DateOfJoining", incrementLetter.DateOfJoining);
                parameters.Add("@CurrentSalary", incrementLetter.CurrentSalary);
                parameters.Add("@IncrementAmount", incrementLetter.IncrementAmount);
                parameters.Add("@NewSalary", incrementLetter.NewSalary);
                parameters.Add("@EffectiveFrom", incrementLetter.EffectiveFrom);
                parameters.Add("@Reason", incrementLetter.Reason);
                parameters.Add("@IssueDate", incrementLetter.IssueDate);
                parameters.Add("@TermsAndConditions", incrementLetter.TermsAndConditions);
                parameters.Add("@CreatedBy", incrementLetter.CreatedBy);     // Fixed casing
                parameters.Add("@CreatedOn", incrementLetter.CreatedOn);     // Fixed casing
                parameters.Add("@CompanyId", incrementLetter.companyId);     // Keep consistent with DB

                string sql = @"
                    INSERT INTO IncrementLetter
                    (EmployeeId, FullName, Designation, Department, DateOfJoining,
                     CurrentSalary, IncrementAmount, NewSalary, EffectiveFrom,
                     Reason, IssueDate, TermsAndConditions, CreatedBy, CreatedOn, CompanyId)
                    OUTPUT INSERTED.IncrementId
                    VALUES
                    (@EmployeeId, @FullName, @Designation, @Department, @DateOfJoining,
                     @CurrentSalary, @IncrementAmount, @NewSalary, @EffectiveFrom,
                     @Reason, @IssueDate, @TermsAndConditions, @CreatedBy, @CreatedOn, @CompanyId);
                ";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateIncrementLetterAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<List<IncrementLetter>> GetAllIncrementLetters(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM IncrementLetter
                    WHERE CompanyId = @CompanyId
                    ORDER BY IssueDate DESC
                ";
                var result = await connection.QueryAsync<IncrementLetter>(sql, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllIncrementLetters failed: " + ex.Message);
                throw;
            }
        }

        public async Task<IncrementLetter?> GetIncrementLetterById(int incrementId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM IncrementLetter
                    WHERE IncrementId = @IncrementId AND CompanyId = @CompanyId
                ";
                return await connection.QueryFirstOrDefaultAsync<IncrementLetter>(
                    sql, new { IncrementId = incrementId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetIncrementLetterById failed: " + ex.Message);
                throw;
            }
        }
    }
}
