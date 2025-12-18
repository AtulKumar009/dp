using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Exceptions
{
    public class UserFriendlyException : Exception
    {
        public int StatusCode { get; }

        public UserFriendlyException(string message, int statusCode = 400)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public UserFriendlyException(int statusCode, string message)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
