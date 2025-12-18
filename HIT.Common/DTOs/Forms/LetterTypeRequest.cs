using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Forms
{
    public class LetterTypeRequest
    {
        public int LetterTypeId { get; set; }
        public string LetterType { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
