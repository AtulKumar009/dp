using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface ILetterOfIntentRepository
    {
        Task<LetterOfIntent> GetLetterOfIntentById(int LOIId, int companyId);
        Task<List<LetterOfIntent>>GetAllLetterOfIntent(int companyId);
        Task<int> CreateLetterOfIntentAsync(LetterOfIntent letterOfIntent);
    }
}
