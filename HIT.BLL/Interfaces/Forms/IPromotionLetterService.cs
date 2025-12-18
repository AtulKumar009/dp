using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.Common.DTOs.Forms.PromotionLetterDTO;
using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IPromotionLetterService
    {
        Task<PromotionLetterResponseDTO> CreateAsync(
            PromotionLetterRequestDTO dto,
            string? pdfUrl);

        Task<PromotionLetterResponseDTO?> GetByIdAsync(int id);
        Task<List<PromotionLetterResponseDTO>> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}
