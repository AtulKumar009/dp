using HIT.DAL.Models.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IAppointmentLetterRepository
    {
        Task<int> CreateAppointmentLetterAsync(AppointmentLetter appointmentLetter);
        Task<List<AppointmentLetter>> GetAllAppointmentLettersAsync(int companyId);
        Task<AppointmentLetter> GetAppointmentLetterByIdAsync(int appointmentId, int companyId);

    }
}
