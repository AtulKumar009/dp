using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.BLL.Services.Forms;
using HIT.Common.DTOs.Forms;
using HIT.Common.DTOs.Forms.LetterOfIntentDTO;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
        public class AppointmentLetterController : ControllerBase
        {
            private readonly IAppointmentLetterService _service;
            private readonly ICloudinaryService _cloudinary;
            private readonly IEmailService _emailService;

        public AppointmentLetterController(
    IAppointmentLetterService service,
    ICloudinaryService cloudinary,
    IEmailService emailService)
        {
            _service = service;
            _cloudinary = cloudinary;
            _emailService = emailService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] AppointmentLetterRequestDto dto)
        {
            string? pdfUrl = null;
            byte[]? fileBytes = null;
            string? fileName = null;
            string? contentType = null;

            // 📄 Upload Appointment Letter PDF
            if (dto.File != null)
            {
                using var ms = new MemoryStream();
                await dto.File.CopyToAsync(ms);

                fileBytes = ms.ToArray();
                fileName = dto.File.FileName;
                contentType = dto.File.ContentType;

                using var stream = new MemoryStream(fileBytes);
                pdfUrl = await _cloudinary.UploadFileAsync(
                    stream,
                    fileName,
                    "appointment-letters"
                );
            }

            // 🧾 Save Appointment Letter
            var result = await _service.CreateAsync(dto, pdfUrl);

            // 📧 SEND APPOINTMENT LETTER EMAIL
            if (!string.IsNullOrWhiteSpace(dto.Email) && fileBytes != null)
            {
                var emailBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
</head>
<body style='font-family: Arial, Helvetica, sans-serif; color:#333; line-height:1.6;'>

    <p>Dear <strong>{dto.EmployeeName}</strong>,</p>

    <p>
        We are pleased to offer you an appointment with our organization.
    </p>

    <p>
        Please find attached your <strong>Appointment Letter</strong>, 
        which outlines the terms and conditions of your employment, 
        including your designation, compensation, and joining details.
    </p>

    <p>
        Kindly review the document carefully and reach out to the HR department 
        should you have any questions or require clarification.
    </p>

    <p>
        We look forward to welcoming you to our team and wish you a successful 
        and rewarding association with us.
    </p>

    <br/>

    <p>
        Warm regards,<br/>
        <strong>HR Team</strong><br/>
        Company HR Department
    </p>

    <hr style='margin-top:30px;' />

    <p style='font-size:12px; color:#777;'>
        This is a system-generated email. Please do not reply directly to this message.
    </p>

</body>
</html>
";

                await _emailService.SendEmailWithAttachmentsAsync(
                    dto.Email,
                    "Appointment Letter – Offer of Employment",
                    emailBody,
                    new List<EmailAttachment>
                    {
                new EmailAttachment
                {
                    FileName = fileName!,
                    FileBytes = fileBytes,
                    ContentType = contentType!
                }
                    },
                    isHtml: true
                );
            }

            return Ok(result);
        }


        [HttpGet("{id}")]
            public async Task<IActionResult> Get(int id)
            {
                var result = await _service.GetByIdAsync(id);
                return result == null ? NotFound() : Ok(result);
            }

            [HttpGet("all")]
            public async Task<IActionResult> GetAll()
                => Ok(await _service.GetAllAsync());


            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
                => Ok(await _service.DeleteAsync(id));
            
    }
}
