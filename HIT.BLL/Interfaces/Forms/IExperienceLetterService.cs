using HIT.BLL.DTOs.Forms;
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
        Task<ExperienceLetterResponseDTO> CreateAsync(
             ExperienceLetterRequestDTO dto,
             string? pdfUrl);

        Task<ExperienceLetterResponseDTO?> GetByIdAsync(int id);
        Task<List<ExperienceLetterResponseDTO>> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}
