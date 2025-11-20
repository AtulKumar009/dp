using HIT.BLL.Interfaces.PunchType;
using HIT.Common.DTOs.PunchType;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.PunchType
{
    [Route("api/[controller]")]
    [ApiController]
    public class PunchTypeController : ControllerBase
    {
        private readonly IPunchTypeService _punchTypeService;

        public PunchTypeController(IPunchTypeService punchTypeService)
        {
            _punchTypeService = punchTypeService;
        }

        // -------------------------------
        // GET: api/PunchType
        // -------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _punchTypeService.GetAllPunchTypes();
                return Ok(new
                {
                    success = true,
                    message = "Punch types fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching punch types",
                    error = ex.Message
                });
            }
        }

        // -------------------------------
        // GET: api/PunchType/{id}
        // -------------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _punchTypeService.GetPunchTypesById(id);
                if (result == null || result.Count == 0)
                    return NotFound(new { success = false, message = $"Punch type with id {id} not found" });

                return Ok(new
                {
                    success = true,
                    message = "Punch type fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error fetching punch type with id {id}",
                    error = ex.Message
                });
            }
        }

        // -------------------------------
        // POST: api/PunchType
        // -------------------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PunchTypeMasterRequest request)
        {
            try
            {
                var created = await _punchTypeService.CreatePunchType(request);
                return CreatedAtAction(nameof(GetById), new { id = created.PunchTypeId }, new
                {
                    success = true,
                    message = "Punch type created successfully",
                    data = created
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error creating punch type",
                    error = ex.Message
                });
            }
        }


    
    }
}
