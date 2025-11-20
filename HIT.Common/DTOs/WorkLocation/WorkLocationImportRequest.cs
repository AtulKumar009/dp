using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.WorkLocation
{
    public class WorkLocationImportRequest
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
