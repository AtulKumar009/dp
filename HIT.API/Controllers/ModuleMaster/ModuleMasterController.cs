
using DocumentFormat.OpenXml.Drawing.Charts;
using HIT.BLL.Interfaces.ModuleMaster;
using HIT.Common.DTOs.ModuleMaster;
using Microsoft.AspNetCore.Mvc;


namespace HIT.API.Controllers.ModuleMaster
{

    [ApiController]
    [Route("api/[controller]")]
    public class ModuleMasterController :ControllerBase
    {

        private readonly IModuleService _moduleService;

        public ModuleMasterController(IModuleService moduleService)
        {
            _moduleService = moduleService;
        }


        [HttpPost]
        public async Task<IActionResult> CreateModuleMaster([FromBody] ModuleModelRequest moduleModelRequest)
        {
            try
            {
                if (moduleModelRequest == null)
                {
                    return BadRequest(new
                    {
                        message = "Invalid Request Data"
                    });
                }

                    var result = await _moduleService.CreateModuleAsync(moduleModelRequest);
                    return Ok(new
                    {
                        StatusCode = 200,
                        Message = "Module Added Sucessfully",
                        Data = result
                    });
                
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
       public async Task<IActionResult> GetAllModuleAsync()
        {
            try
            {
                var result = await _moduleService.GetAllModulesAsync();
                return Ok(new
                {
                    statusCode = 200,
                    Message = "Module Data Fecthed sucessfuly",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

    }
}
