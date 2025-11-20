using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IOTPService
    {
        string GenerateOtp();
        Task SaveOtpAsync(string contact, string otp);
        Task SendOtpAsync(string contact, string otp);
    }
}
