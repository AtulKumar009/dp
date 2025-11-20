using HIT.Common.DTOs.Forms.OfferLetterDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IOfferLetterService
    {
        Task<OfferLetterResponseDto> CreateOfferLetterAsync(OfferLetterRequestDto request );
        Task<OfferLetterResponseDto> GetOfferLetterByIdAsync(int offerId);
        Task<List<OfferLetterResponseDto>> GetAllOfferLettersAsync();
    }

}
