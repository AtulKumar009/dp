using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Interfaces
{
    public interface ITokenHelper
    {
        string GenerateJwt(User user);
        string GenerateEmployeeJwt(int employeeId, string name, string email, int companyId, double latitude, double longitude);
        int? GetCompanyIdFromToken(string token);
        int? GetCompanyIdFromHttpContext(HttpContext httpContext);
    }
}
