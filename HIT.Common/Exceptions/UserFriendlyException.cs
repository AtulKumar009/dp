using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Exceptions
{
    public class UserFriendlyException : Exception
    {
        private int v1;
        private string v2;

        public int StatusCode { get; }

        public UserFriendlyException(string message, int statusCode = 400)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public UserFriendlyException(int v1, string v2)
        {
            this.v1 = v1;
            this.v2 = v2;
        }
    }
}
