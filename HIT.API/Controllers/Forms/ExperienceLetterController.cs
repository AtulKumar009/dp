using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.ExperienceLetterDTO;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExperienceLetterController : ControllerBase
    {
        private readonly IExperienceLetterService _service;
        private readonly ICloudinaryService _cloudinary;
        private readonly IEmailService _emailService;

        public ExperienceLetterController(
            IExperienceLetterService service,
            ICloudinaryService cloudinary,
            IEmailService emailService)
        {
            _service = service;
            _cloudinary = cloudinary;
            _emailService = emailService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] ExperienceLetterRequestDTO dto)
        {
            string? pdfUrl = null;
            byte[]? fileBytes = null;
            string? fileName = null;
            string? contentType = null;

            // 📄 Upload Experience Letter PDF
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
                    "experience-letters"
                );
            }

            // 🧾 Save Experience Letter
            var result = await _service.CreateAsync(dto, pdfUrl);

            // 📧 Send Experience Letter Email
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
        This is to certify that you were employed with our organization from
        <strong>{dto.DateOfJoining:dd MMM yyyy}</strong> to
        <strong>{dto.LastWorkingDay:dd MMM yyyy}</strong>.
    </p>

    <p>
        During your tenure, you served as <strong>{dto.Designation}</strong>
        in the <strong>{dto.Department}</strong> department.
        We found your conduct and performance to be satisfactory.
    </p>

    <p>
        Please find attached your <strong>Experience Letter</strong> for your records.
        We wish you success in all your future endeavors.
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
</html>";

                await _emailService.SendEmailWithAttachmentsAsync(
                    dto.Email,
                    "Experience Letter",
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
