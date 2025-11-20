using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IOTPRepository
    {
        Task SaveOtpAsync(string contact, string otp);
        Task<bool> ValidateOtpAsync(string contact, string otp);
        Task MarkOtpUsedAsync(string contact, string otp);
    }
}
