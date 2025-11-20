using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.ShiftModles;
using HIT.DAL.Models;     





namespace HIT.DAL.Models.ShiftRelations
{
    public class DepartmentShift
    {
        public int ShiftId { get; set; }
        public Shift Shift { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public  int CompanyId { get; set; }
    }
}
