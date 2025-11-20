using HIT.DAL.Models.Forms.IncrementLetterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IIncrementLetterRepository
    {
        Task<int> CreateIncrementLetterAsync(IncrementLetter incrementLetter);
        Task<List<IncrementLetter>> GetAllIncrementLetters(int companyId);
        Task<IncrementLetter?> GetIncrementLetterById(int incrementId, int companyId);
    }

}