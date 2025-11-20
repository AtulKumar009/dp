using HIT.Common.DTOs.Forms.NominationDeclarationDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface INominationDeclarationService
    {
        
        Task<int> CreateNominationDeclarationAsync(NominationDeclarationRequestDTO request);
        Task<NominationDeclarationResponseDTO> GetNominationDeclarationByIdAsync(int declarationId);

        Task<List<NominationDeclarationResponseDTO>> GetAllNominationDeclarationsAsync();
    }
}
