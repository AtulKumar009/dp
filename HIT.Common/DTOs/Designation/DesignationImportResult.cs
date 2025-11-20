using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Designation
{
    public class DesignationImportResult
    {
        public int[] InsertedIds { get; set; } = [];
        public List<string> SkippedDuplicates { get; set; } = [];
    }
}
