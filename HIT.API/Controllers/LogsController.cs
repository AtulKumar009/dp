using HIT.API.Middleware;
using HIT.Common.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Mvc;


namespace HIT.API.Controllers
{


    [ApiController]
    [Route("api/logs")]
    public class LogsController : ControllerBase
    {
        private readonly ITokenHelper _tokenHelper;

        public LogsController(ITokenHelper tokenHelper)
        {
            _tokenHelper = tokenHelper;
        }

        [HttpGet("token")]
        public IActionResult GetOwnerToken([FromQuery] int companyId)
        {
            // Create a fake "owner" user for logs access
            var ownerUser = new User
            {
                UserId = 0, // dummy ID
                Name = "Owner",
                EmailOrPhone = "owner@company.com",
                Role = "Owner", // can be special role
                CompanyId = companyId,
                Latitude = 0,
                Longitude = 0
            };

            var token = _tokenHelper.GenerateJwt(ownerUser);
            return Ok(new { token });
        }
    }

}
