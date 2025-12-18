using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.PromotionLetterDTO;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PromotionLetterController : ControllerBase
    {
        private readonly IPromotionLetterService _service;
        private readonly ICloudinaryService _cloudinary;
        private readonly IEmailService _emailService;

        public PromotionLetterController(
            IPromotionLetterService service,
            ICloudinaryService cloudinary,
            IEmailService emailService)
        {
            _service = service;
            _cloudinary = cloudinary;
            _emailService = emailService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] PromotionLetterRequestDTO dto)
        {
            string? pdfUrl = null;
            byte[]? fileBytes = null;
            string? fileName = null;
            string? contentType = null;

            // 📄 Upload Promotion Letter PDF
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
                    "promotion-letters"
                );
            }

            // 🧾 Save Promotion Letter
            var result = await _service.CreateAsync(dto, pdfUrl);

            // 📧 SEND PROMOTION LETTER EMAIL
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
        We are pleased to inform you that, based on your consistent performance,
        dedication, and valuable contribution to the organization, you have been
        promoted to the position of <strong>{dto.NewDesignation}</strong>.
    </p>

    <p>
        This promotion will be effective from 
        <strong>{dto.EffectiveFrom:dd MMM yyyy}</strong>.
        Please refer to the attached <strong>Promotion Letter</strong> for
        detailed terms and conditions related to your promotion.
    </p>

    <p>
        We sincerely appreciate your hard work and commitment and look forward
        to your continued growth and success in your new role.
    </p>

    <p>
        Should you have any questions or require further clarification,
        please feel free to contact the HR department.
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
                    "Promotion Letter – Career Advancement Notification",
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
