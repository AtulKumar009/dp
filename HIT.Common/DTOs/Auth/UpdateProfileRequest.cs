using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class UpdateProfileRequest
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; } // or keep null
        public Stream? ImageStream { get; set; }
        public string? FileName { get; set; }
    }
}
