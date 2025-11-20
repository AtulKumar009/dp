using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class EmployeePolicyMappingListResponseDto
    {
        public List<EmployeePolicyMappingResponseDto> Mappings { get; set; } = new();
        public int TotalCount => Mappings.Count;

       
    }
}
