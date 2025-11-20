
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using HIT.BLL.Interfaces.Policy;
using HIT.DAL.Models.Policy;

namespace HIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayListMasterController : ControllerBase
    {
        private readonly IHolidayListService _holidayService;

        public HolidayListMasterController(IHolidayListService holidayService)
        {
            _holidayService = holidayService;
        }

        [HttpPost("create-or-update")]
        public async Task<IActionResult> CreateOrUpdate(HolidayListMaster holiday)
        {
            try
            {
                var result = await _holidayService.CreateOrUpdateHolidayAsync(holiday);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error occurred while creating or updating holiday.", error = ex.Message });
            }
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var holidays = await _holidayService.GetAllHolidaysAsync();
                return Ok(holidays);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error occurred while retrieving holidays.", error = ex.Message });
            }
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var holiday = await _holidayService.GetHolidayByIdAsync(id);
                if (holiday == null)
                    return NotFound(new { message = "Holiday not found." });

                return Ok(holiday);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error occurred while retrieving holiday.", error = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _holidayService.DeleteHolidayAsync(id);
                if (result)
                {
                    return Ok(new { success = true, message = "Holiday deleted successfully." });
                }
                else
                {
                    return NotFound(new { success = false, message = "Holiday not found or already deleted." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error occurred while deleting holiday.", error = ex.Message });
            }
        }
    }
}
