using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.FullFinalLetterDTO;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FullFinalLetterController : ControllerBase
    {
        private readonly IFullFinalLetterService _service;
        private readonly ICloudinaryService _cloudinary;
        private readonly IEmailService _emailService;

        public FullFinalLetterController(
            IFullFinalLetterService service,
            ICloudinaryService cloudinary,
            IEmailService emailService)
        {
            _service = service;
            _cloudinary = cloudinary;
            _emailService = emailService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] FullFinalLetterRequestDTO dto)
        {
            string? pdfUrl = null;
            byte[]? fileBytes = null;
            string? fileName = null;
            string? contentType = null;

            // 📄 Upload PDF (if provided)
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
                    "fullfinal-letters"
                );
            }

            // 🧾 Save Full & Final Letter
            var result = await _service.CreateAsync(dto, pdfUrl);

            // 📧 Send Email with Attachment (if email provided)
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
        Please find attached your <strong>Full & Final Settlement Letter</strong> for your records.
        We appreciate your contributions and dedication to the organization.
    </p>

    <p>
        If you have any questions or require further assistance, 
        please contact the HR department.
    </p>

    <br/>

    <p>
        Warm regards,<br/>
        <strong>HR Team</strong><br/>
        Company HR Department
    </p>

    <hr style='margin-top:30px;' />

    <p style='font-size:12px; color:#777;'>
        This is a system-generated email. Please do not reply to this message.
    </p>
</body>
</html>
";

                await _emailService.SendEmailWithAttachmentsAsync(
                    dto.Email,
                    "Full & Final Settlement Letter",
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
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return Ok(deleted);
        }
    }
}
