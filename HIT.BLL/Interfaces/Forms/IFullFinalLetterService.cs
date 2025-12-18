using HIT.Common.DTOs.Forms.ExperienceLetterDTO;
using HIT.Common.DTOs.Forms.FullFinalLetterDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IFullFinalLetterService
    {
        Task<FullFinalLetterResponseDTO> CreateAsync(
             FullFinalLetterRequestDTO dto,
             string? pdfUrl);

        Task<FullFinalLetterResponseDTO?> GetByIdAsync(int id);
        Task<List<FullFinalLetterResponseDTO>> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }

}
