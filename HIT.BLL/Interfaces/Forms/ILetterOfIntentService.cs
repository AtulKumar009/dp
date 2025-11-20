using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.DTOs.Forms.LetterOfIntentDTO;

namespace HIT.BLL.Interfaces.Forms
{
    public interface ILetterOfIntentService
    {
        Task<LetterOfIntentResponseDto?>GetLetterOfIntentByIdAsync(int LOIId);
        Task<List<LetterOfIntentResponseDto>> GetAllLetterOfIntent();
        Task<LetterOfIntentResponseDto> CreateLetterOfIntentAsync(LetterOfIntentRequestDto request);
    }
}
