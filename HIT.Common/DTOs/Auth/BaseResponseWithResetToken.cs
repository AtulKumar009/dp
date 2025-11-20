using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class BaseResponseWithResetToken : BaseResponse
    {
        public string ResetToken { get; set; } = string.Empty;
    }
}
