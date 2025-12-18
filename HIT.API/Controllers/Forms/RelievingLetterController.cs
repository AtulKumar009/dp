using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.RelievingLetterDTO;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RelievingLetterController : ControllerBase
    {
        private readonly IRelievingLetterService _service;
        private readonly ICloudinaryService _cloudinary;
        private readonly IEmailService _emailService;

        public RelievingLetterController(
            IRelievingLetterService service,
            ICloudinaryService cloudinary,
            IEmailService emailService)
        {
            _service = service;
            _cloudinary = cloudinary;
            _emailService = emailService;
        }

        // ✅ CREATE RELIEVING LETTER
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] RelievingLetterRequestDTO dto)
        {
            string? pdfUrl = null;
            byte[]? fileBytes = null;
            string? fileName = null;
            string? contentType = null;

            // 📄 Upload Relieving Letter PDF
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
                    "relieving-letters"
                );
            }

            // 🧾 Save Relieving Letter
            var result = await _service.CreateAsync(dto, pdfUrl);

            // 📧 SEND RELIEVING LETTER EMAIL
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
        This is to formally acknowledge that your employment with the organization
        has concluded effective from <strong>{dto.LastWorkingDay:dd MMM yyyy}</strong>.
    </p>

    <p>
        We confirm that you have been officially relieved from your duties and
        responsibilities as per company records.
    </p>

    <p>
        Please find attached your <strong>Relieving Letter</strong> for your
        reference and future use.
    </p>

    <p>
        We sincerely appreciate your contribution during your tenure with us and
        wish you success in your future endeavors.
    </p>

    <p>
        Should you require any further assistance or clarification, please feel
        free to reach out to the HR department.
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
</html>";

                await _emailService.SendEmailWithAttachmentsAsync(
                    dto.Email,
                    "Relieving Letter",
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

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        // ✅ GET ALL
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteAsync(id));
    }
}
