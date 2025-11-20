using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Interfaces
{
    public interface ISmsService
    {
        Task SendSmsAsync(string phoneNumber);
        Task<bool> VerifyOtpAsync(string phoneNumber, string code);
        Task SendCustomSmsAsync(string phoneNumber, string message);
    }
}
