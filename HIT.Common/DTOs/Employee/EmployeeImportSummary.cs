using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Employee
{
    public class EmployeeImportSummary
    {

        public int TotalProcessed { get; set; }
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> SkippedDuplicates { get; set; } = new();
        public List<string> CreatedDepartments { get; set; } = new();
        public List<string> CreatedDesignations { get; set; } = new();
        public List<string> CreatedWorkLocations { get; set; } = new();
        public List<string> CreatedPaySchedules { get; set; } = new();
    }
}
