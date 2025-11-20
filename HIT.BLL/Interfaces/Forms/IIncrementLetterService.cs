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
        // Create a new increment letter
        Task<IncrementLetterResponseDTO> CreateIncrementLetterAsync(IncrementLetterRequestDTO request);

        // Get a single increment letter by ID
        Task<IncrementLetterResponseDTO?> GetIncrementLetterByIdAsync(int incrementId);

        // Get all increment letters for the current company
        Task<List<IncrementLetterResponseDTO>> GetAllIncrementLettersAsync();
    }

}
