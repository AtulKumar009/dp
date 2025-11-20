using HIT.Common.DTOs.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IAppointmentLetterService
    {
       
        Task<List<AppointmentLetterResponseDto>> GetAllAppointmentLettersAsync();
        Task<AppointmentLetterResponseDto> GetAppointmentLetterByIdAsync(int appointmentId);
        Task<AppointmentLetterResponseDto> CreateAppointmentLetterAsync(
      AppointmentLetterRequestDto request,
      IFormFile signatureFile,
      IFormFile? companyLogoFile = null);

    }
}
