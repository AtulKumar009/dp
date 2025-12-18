using HIT.Common.DTOs.Forms.LetterOfIntentDTO;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface ILetterOfIntentService
    {
        Task<LetterOfIntentResponseDto> CreateAsync(
            LetterOfIntentRequestDto dto,
            string? pdfUrl);

        Task<LetterOfIntentResponseDto?> GetByIdAsync(int id);
        Task<List<LetterOfIntentResponseDto>> GetAllAsync();
        Task<bool> DeleteAsync(int id);
        Task<bool> AcceptAsync(int loiId);
    }

    
    }
