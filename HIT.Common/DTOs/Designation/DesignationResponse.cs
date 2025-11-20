using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Designation
{
    public class DesignationResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Level { get; set; }
        public int CompanyId { get; set; }
    }
}
