using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms.FieldMasterModel
{
    public class FieldMaster
    {
        public int FieldId { get; set; }            // PK
        public string FieldName { get; set; }       // "LinkedIn Profile"
        public string FieldType { get; set; }       // "Text", "Number", "Date", "File", "Dropdown"
        public bool IsRequired { get; set; }        // true/false
        public string Placeholder { get; set; }     // "Enter your LinkedIn URL"
       
        public int companyId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

}
