using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms;
using HIT.Common.DTOs.Forms.IncrementLetterDTO;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Ensure only authenticated users can access
    public class IncrementLetterController : ControllerBase
    {
        private readonly IIncrementLetterService _service;
        private readonly ICloudinaryService _cloudinary;
        private readonly IEmailService _emailService;

        public IncrementLetterController(
    IIncrementLetterService service,
    ICloudinaryService cloudinary,
    IEmailService emailService)
        {
            _service = service;
            _cloudinary = cloudinary;
            _emailService = emailService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] IncrementLetterRequestDTO dto)
        {
            string? pdfUrl = null;
            byte[]? fileBytes = null;
            string? fileName = null;
            string? contentType = null;

            // 📄 Upload Increment Letter PDF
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
                    "increment-letters"
                );
            }

            // 🧾 Save Increment Letter
            var result = await _service.CreateAsync(dto, pdfUrl);

            // 📧 SEND Increment Letter EMAIL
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
        We are pleased to inform you that your performance and contribution
        to the organization have been recognized.
    </p>

    <p>
        Please find attached your <strong>Increment Letter</strong>, which outlines
        the revised salary structure effective from 
        <strong>{dto.EffectiveFrom:dd MMM yyyy}</strong>.
    </p>

    <p>
        Should you have any questions or need clarification,
        please feel free to reach out to the HR department.
    </p>

    <p>
        Congratulations, and we look forward to your continued success with us.
    </p>

    <br/>

    <p>
        Warm regards,<br/>
        <strong>HR Team</strong><br/>
        Company HR Department
    </p>

    <hr style='margin-top:30px;' />

    <p style='font-size:12px; color:#777;'>
        This is a system-generated email. Please do not reply directly.
    </p>

</body>
</html>";

                await _emailService.SendEmailWithAttachmentsAsync(
                    dto.Email,
                    "Increment Letter – Salary Revision",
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
