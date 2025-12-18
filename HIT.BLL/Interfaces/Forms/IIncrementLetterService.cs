using HIT.Common.DTOs.Forms;
using HIT.Common.DTOs.Forms.IncrementLetterDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IIncrementLetterService
    {
        Task<IncrementLetterResponseDTO> CreateAsync(
              IncrementLetterRequestDTO dto,
              string? pdfUrl);

        Task<IncrementLetterResponseDTO?> GetByIdAsync(int id);
        Task<List<IncrementLetterResponseDTO>> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }

}
