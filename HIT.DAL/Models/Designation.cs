using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
    public class Designation
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Level { get; set; }
        public int CompanyId { get; set; }
    }
}
