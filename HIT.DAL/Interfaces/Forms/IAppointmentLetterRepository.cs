using HIT.DAL.Models.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IAppointmentLetterRepository
    {
        Task<AppointmentLetter> AddAsync(AppointmentLetter entity, IDbTransaction? transaction = null);
        Task<AppointmentLetter?> GetByIdAsync(int id, int companyId);
        Task<List<AppointmentLetter>> GetAllAsync(int companyId);
        Task<bool> DeleteAsync(int id, int companyId, IDbTransaction? transaction = null);
    }
}
