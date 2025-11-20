using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.ExperienceLetterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class ExperienceLetterRepository : BaseRepository, IExperienceLetterRepository
    {
        public async Task<List<ExperienceLetter>> GetAllExperienceLetterAsync(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var query = "SELECT * FROM ExperienceLetter WHERE CompanyId = @CompanyId";
                var result = await conn.QueryAsync<ExperienceLetter>(query, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllExperienceLetterAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreateExperienceLetterAsync(ExperienceLetter experienceLetter)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@OrganizationName", experienceLetter.OrganizationName);
                parameters.Add("@OrganizationAddress", experienceLetter.OrganizationAddress);
                parameters.Add("@EmployeeName", experienceLetter.EmployeeName);
                parameters.Add("@FatherName", experienceLetter.FatherName);
                parameters.Add("@Designation", experienceLetter.Designation);
                parameters.Add("@Department", experienceLetter.Department);
                parameters.Add("@StartDate", experienceLetter.StartDate);
                parameters.Add("@EndDate", experienceLetter.EndDate);
                parameters.Add("@IssueDate", experienceLetter.IssueDate);
                parameters.Add("@Remark", experienceLetter.Remark);
                parameters.Add("@ClosingRemark", experienceLetter.ClosingRemark);
                parameters.Add("@FinalWish", experienceLetter.FinalWish);
                parameters.Add("@AuthorizedPersonName", experienceLetter.AuthorizedPersonName);
                parameters.Add("@AuthorizedDesignation", experienceLetter.AuthorizedDesignation);
                parameters.Add("@DigitalSignatureUrl", experienceLetter.DigitalSignatureUrl);
                parameters.Add("@CompanyLogoUrl", experienceLetter.CompanyLogoUrl);
                parameters.Add("@CompanyId", experienceLetter.CompanyId);
                parameters.Add("@CreatedBy", experienceLetter.CreatedBy);
                parameters.Add("@CreatedOn", experienceLetter.CreatedOn);
                parameters.Add("@UpdatedBy", experienceLetter.UpdatedBy);
                parameters.Add("@UpdatedOn", experienceLetter.UpdatedOn);

                string sql = @"
INSERT INTO ExperienceLetter(
    OrganizationName, OrganizationAddress, EmployeeName, FatherName, Designation, 
    Department, StartDate, EndDate, IssueDate, Remark, ClosingRemark, 
    FinalWish, AuthorizedPersonName, AuthorizedDesignation, DigitalSignatureUrl, CompanyLogoUrl, CompanyId,
    CreatedBy, CreatedOn, UpdatedBy, UpdatedOn
)
OUTPUT INSERTED.ExperienceLetterId
VALUES(
    @OrganizationName, @OrganizationAddress, @EmployeeName, @FatherName, @Designation, 
    @Department, @StartDate, @EndDate, @IssueDate, @Remark, @ClosingRemark, 
    @FinalWish, @AuthorizedPersonName, @AuthorizedDesignation, @DigitalSignatureUrl, @CompanyLogoUrl, @CompanyId,
    @CreatedBy, @CreatedOn, @UpdatedBy, @UpdatedOn
);
";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateExperienceLetterAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<ExperienceLetter> GetExperienceLetterByIdAsync(int experienceLetterId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
SELECT * FROM ExperienceLetter 
WHERE ExperienceLetterId = @ExperienceLetterId AND IsActive = 1 AND CompanyId = @CompanyId
";
                return await connection.QueryFirstOrDefaultAsync<ExperienceLetter>(sql, new { ExperienceLetterId = experienceLetterId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetExperienceLetterByIdAsync failed: " + ex.Message);
                throw;
            }
        }
    }
}
