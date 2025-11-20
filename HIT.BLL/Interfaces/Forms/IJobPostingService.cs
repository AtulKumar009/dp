using HIT.Common.DTOs.Forms.JobPostingDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IJobPostingService
    {
        Task<int> CreateJobPostingAsync(JobPostingRequestDto request);
        //Task<int> UpdateJobPostingAsync(int jobId, JobPostingRequestDto request);
        //Task<int> DeleteJobPostingAsync(int jobId, int companyId);
        Task<IEnumerable<JobPostingResponseDto>> GetAllJobPostingsToApplyAsync();
        Task<JobPostingResponseDto> GetJobPostingByIdAsync(int jobId);
    }
}
