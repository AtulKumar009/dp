using HIT.DAL.Models.EmployeeEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApplyLeave
{
    public class EmployeeLeaveMaster
    {
        public int ApplyLeaveId { get; set; }       

        public int EmployeeId { get; set; }         
        public int CompanyId { get; set; }          
        public int LeaveTypeId { get; set; }
        public string LeaveName { get; set; }
        public string LeaveCode { get; set; }

        public DateTime FromDate { get; set; }      
        public DateTime ToDate { get; set; }         
        public string Reason { get; set; }          
        public int Status { get; set; }           
        public int? ApprovedBy { get; set; }         
        public int SubmittedBy { get; set; }         
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
