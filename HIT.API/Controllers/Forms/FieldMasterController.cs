using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.JobApplicationDTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [ApiController]
    [Route("api/[controller]")]
    public class FieldMasterController : ControllerBase
    {
        private readonly IFieldMasterService _fieldMasterService;

        public FieldMasterController(IFieldMasterService fieldMasterService)
        {
            _fieldMasterService = fieldMasterService;
        }

        // ✅ Create FieldMaster
        [HttpPost("create")]
        public async Task<IActionResult> CreateFieldMaster([FromBody] FieldMasterRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { StatusCode = 400, Message = "Invalid request" });

                var result = await _fieldMasterService.CreatefieldMasterAsync(request);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "FieldMaster created successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Error creating FieldMaster", Error = ex.Message });
            }
        }

        // ✅ Get All FieldMasters
        [HttpGet("all")]
        public async Task<IActionResult> GetAllFieldMasters()
        {
            try
            {
                var result = await _fieldMasterService.GetAllFieldMastersAsync();

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "FieldMasters fetched successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Error fetching FieldMasters", Error = ex.Message });
            }
        }

        // ✅ Get FieldMaster by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFieldMasterById(int id)
        {
            try
            {
                var result = await _fieldMasterService.GetFiledMasterByIdAsync(id);

                if (result == null)
                    return NotFound(new { StatusCode = 404, Message = $"FieldMaster with ID {id} not found" });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "FieldMaster fetched successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Error fetching FieldMaster", Error = ex.Message });
            }
        }
    }
}
