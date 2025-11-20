using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApprovalEngine
{
    public class RequestTypeMaster
    {
        public int RequestTypeId { get; set; }         
        public string RequestTypeName { get; set; } = null!; 
        public string? RequestTypeCode { get; set; }        
        public int CompanyId { get; set; }            
        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedOn { get; set; }      
    }
}
