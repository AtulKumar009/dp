using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IOfferLetterRepository
    {
        Task<OfferLetter> CreateOfferLetterAsync(OfferLetter offerLetter);
       // Task<IOfferLetterRepository> CreateOfferLetterAsync(OfferLetter offerLetter);
        Task<OfferLetter> GetOfferLetterById(int OfferId, int companyId);
        Task<List<OfferLetter>> GetAllOfferLetterAsync(int companyId);
    }
}
