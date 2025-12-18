using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IOfferLetterService
    {
        Task<OfferLetterResponseDto> CreateAsync(
            OfferLetterRequestDto dto,
            string? pdfUrl);

        Task<OfferLetterResponseDto?> GetByIdAsync(int id);
        Task<List<OfferLetterResponseDto>> GetAllAsync();
        Task<OfferLetterResponseDto?> UpdateAsync(OfferLetterUpdateRequestDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
