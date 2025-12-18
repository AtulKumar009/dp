using HIT.Common.DTOs.Forms;
using HIT.Common.DTOs.Forms.LetterOfIntentDTO;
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
        Task<AppointmentLetterResponseDto> CreateAsync(
             AppointmentLetterRequestDto dto,
             string? pdfUrl);

        Task<AppointmentLetterResponseDto?> GetByIdAsync(int id);
        Task<List<AppointmentLetterResponseDto>> GetAllAsync();
        Task<bool> DeleteAsync(int id);

    }
}
