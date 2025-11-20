//ing HIT.Common.DTOs.ExperienceLetterDTO;
using HIT.Common.DTOs.Forms.ExperienceLetterDTO;
using HIT.Common.DTOs.OD;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IExperienceLetterService
    {
        //ask<ExperienceLetterServiceResponseDto? > GetExperienceLetterByIdAsync(int experienceLetterId);
        Task<ExperienceLetterResponseDto?> GetExperienceLetterByIdAsync(int ExperienceLetterId);
      
        Task<List<ExperienceLetterResponseDto>> GetAllExperienceLetterAsync();
        Task<ExperienceLetterResponseDto> CreateExperienceLetterAsync(
            ExperienceLetterRequestDto request,
            IFormFile signatureFile);
    }
}
