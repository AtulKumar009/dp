using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.JobPostingModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class JobPostingRepository : BaseRepository, IJobPostingRepository
    {
        public async Task<JobPosting> GetJobPostingById(int jobId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"SELECT * FROM JobPosting WHERE JobId = @JobId AND IsActive = 1 AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<JobPosting>(sql, new { JobId = jobId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetJobPostingById failed: " + ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<JobPosting>> GetAllJobPostingAsync(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                string query = "SELECT * FROM JobPosting WHERE CompanyId = @CompanyId ORDER BY PostedOn DESC";
                var result = await conn.QueryAsync<JobPosting>(query, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllJobPostingAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<JobPosting> CreateJobPostingAsync(JobPosting jobPosting)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@JobTitle", jobPosting.JobTitle);
                parameters.Add("@JobDescription", jobPosting.JobDescription);
                parameters.Add("@Location", jobPosting.Location);
                parameters.Add("@PostedOn", jobPosting.PostedOn);
                parameters.Add("@ClosingDate", jobPosting.ClosingDate);
                parameters.Add("@IsActive", jobPosting.IsActive);
                parameters.Add("@CreatedBy", jobPosting.CreatedBy);
                parameters.Add("@CreatedOn", jobPosting.CreatedOn);
                parameters.Add("@CompanyId", jobPosting.CompanyId);
                parameters.Add("@EmploymentType", jobPosting.EmploymentType);
                parameters.Add("@ExperienceRequired", jobPosting.ExperienceRequired);
                parameters.Add("@EducationRequired", jobPosting.EducationRequired);
                parameters.Add("@SkillsRequired", jobPosting.SkillsRequired);
                parameters.Add("@Department", jobPosting.Department);
                parameters.Add("@JobCategory", jobPosting.JobCategory);
                parameters.Add("@SalaryMin", jobPosting.SalaryMin);
                parameters.Add("@SalaryMax", jobPosting.SalaryMax);
                parameters.Add("@IsRemote", jobPosting.IsRemote);
                parameters.Add("@JobBenefits", jobPosting.JobBenefits);
                parameters.Add("@Tags", jobPosting.Tags);

                string sql = @"
                    INSERT INTO JobPosting 
                    (JobTitle, JobDescription, Location, PostedOn, ClosingDate, IsActive, CreatedBy, CreatedOn, CompanyId,
                     EmploymentType, ExperienceRequired, EducationRequired, SkillsRequired, Department, JobCategory,
                     SalaryMin, SalaryMax, IsRemote, JobBenefits, Tags)
                    OUTPUT INSERTED.JobId
                    VALUES
                    (@JobTitle,@JobDescription,@Location,@PostedOn,@ClosingDate,@IsActive,@CreatedBy,@CreatedOn,@CompanyId,
                     @EmploymentType,@ExperienceRequired,@EducationRequired,@SkillsRequired,@Department,@JobCategory,
                     @SalaryMin,@SalaryMax,@IsRemote,@JobBenefits,@Tags);";

                var newJobId = await connection.ExecuteScalarAsync<int>(sql, parameters);
                jobPosting.JobId = newJobId;
                return jobPosting;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateJobPostingAsync failed: " + ex.Message);
                throw;
            }
        }
    }
}
