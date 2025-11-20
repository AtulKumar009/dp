
using HIT.DAL.Models.ApplyLeave;
using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.JobPostingModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IJobPostingRepository
    {
        Task<JobPosting> CreateJobPostingAsync(JobPosting jobPosting);
        Task<IEnumerable<JobPosting>> GetAllJobPostingAsync(int companyId);
        Task<JobPosting> GetJobPostingById(int jobId, int companyId);
    }
}
