using HIT.DAL.Models.Forms.NominationDeclarationModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface INominationDeclarationRepository
    {
        Task<NominationDeclaration> GetNominationDeclarationById(int declarationId, int companyId);
        Task<List<NominationDeclaration>> GetAllNominationDeclarations(int companyId);
        Task<int> CreateNominationDeclarationAsync(NominationDeclaration nominationDeclaration);
    }
}
