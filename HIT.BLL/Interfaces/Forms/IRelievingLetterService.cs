using HIT.Common.DTOs.Forms.RelievingLetterDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    

    public interface IRelievingLetterService
    {
        Task<RelievingLetterResponseDTO> CreateAsync(
            RelievingLetterRequestDTO dto,
            string? pdfUrl);

        Task<RelievingLetterResponseDTO?> GetByIdAsync(int id);
        Task<List<RelievingLetterResponseDTO>> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}
