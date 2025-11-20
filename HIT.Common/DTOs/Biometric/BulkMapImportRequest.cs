using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class BulkMapImportRequest
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
