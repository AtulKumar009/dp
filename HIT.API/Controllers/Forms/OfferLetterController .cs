using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OfferLetterController : ControllerBase
    {
        private readonly IOfferLetterService _service;
        private readonly ICloudinaryService _cloudinary;

        public OfferLetterController(
            IOfferLetterService service,
            ICloudinaryService cloudinary)
        {
            _service = service;
            _cloudinary = cloudinary;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] OfferLetterRequestDto dto)
        {
            string? pdfUrl = null;

            if (dto.File != null)
            {
                using var stream = dto.File.OpenReadStream();
                pdfUrl = await _cloudinary.UploadFileAsync(
                    stream,
                    dto.File.FileName,
                    "offer-letters");
            }

            return Ok(await _service.CreateAsync(dto, pdfUrl));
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

        [HttpPut("update")]
        public async Task<IActionResult> Update(
            [FromBody] OfferLetterUpdateRequestDto dto)
        {
            var result = await _service.UpdateAsync(dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteAsync(id));
    }
}
