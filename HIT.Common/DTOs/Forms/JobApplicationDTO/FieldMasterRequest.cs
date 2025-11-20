using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Forms.JobApplicationDTO
{
    public class FieldMasterRequest
    {
        public string FieldName { get; set; }       // "LinkedIn Profile"
        public string FieldType { get; set; }       // "Text", "Number", "Date", "File", "Dropdown"
        public bool IsRequired { get; set; }        // true/false
        public string Placeholder { get; set; }     // "Enter your LinkedIn URL"
    }
}
