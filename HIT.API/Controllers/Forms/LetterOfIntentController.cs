using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.LetterOfIntentDTO;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
    {
    [Authorize]
    [ApiController]
        [Route("api/[controller]")]
        public class LetterOfIntentController : ControllerBase
        {
            private readonly ILetterOfIntentService _service;
        private readonly ILogger<LetterOfIntentController> _logger; 
        private readonly ICloudinaryService _cloudinary;
        private readonly IEmailService _emailService;


        public LetterOfIntentController(
                ILetterOfIntentService service,
                ILogger<LetterOfIntentController> logger,
                IEmailService emailService,
                ICloudinaryService cloudinary)
            {
                _service = service;
            _logger = logger;
            _cloudinary = cloudinary;
            _emailService = emailService;
            }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] LetterOfIntentRequestDto dto)
        {
            try
            {
                string? pdfUrl = null;
                byte[]? fileBytes = null;
                string? fileName = null;
                string? contentType = null;

                // 🧪 Basic validation
                if (dto == null)
                    return BadRequest(new { message = "Invalid request data." });

                // 📄 Upload Letter of Intent PDF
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
                        "letters-of-intent"
                    );
                }

                // 🧾 Save Letter of Intent
                var result = await _service.CreateAsync(dto, pdfUrl);

                // 📧 Send Email (non-blocking failure)
                if (!string.IsNullOrWhiteSpace(dto.Email) && fileBytes != null)
                {
                    try
                    {
                        var emailBody = $@"
<!DOCTYPE html>
<html>
<head><meta charset='UTF-8'></head>
<body style='font-family: Arial; color:#333; line-height:1.6;'>
    <p>Dear <strong>{dto.CandidateName}</strong>,</p>

    <p>
        This email is to formally share the <strong>Letter of Intent</strong>
        issued by our organization.
    </p>

    <p>
        Please find the document attached for your reference.
    </p>

    <p>
        Best regards,<br/>
        <strong>HR Team</strong>
    </p>

    <p style='font-size:12px;color:#777;'>
        This is a system-generated email.
    </p>
</body>
</html>";

                        await _emailService.SendEmailWithAttachmentsAsync(
                            dto.Email,
                            "Letter of Intent",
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
                    catch (Exception emailEx)
                    {
                        // 🔥 Email failure should NOT break main flow
                        _logger.LogError(emailEx,
                            "Failed to send Letter of Intent email to {Email}", dto.Email);
                    }
                }

                return Ok(new
                {
                    success = true,
                    message = "Letter of Intent created successfully.",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error while creating Letter of Intent");
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access attempt");
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this action."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error while creating Letter of Intent");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Something went wrong while processing the request. Please try again later."
                });
            }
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

        [HttpPut("{id}/accept")]
        public async Task<IActionResult> Accept(int id)
        {
            await _service.AcceptAsync(id);
            return Ok(new
            {
                message = "Letter of Intent accepted successfully"
            });
        }
    }
   
}
