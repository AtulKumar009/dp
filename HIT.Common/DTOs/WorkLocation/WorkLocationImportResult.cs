using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.WorkLocation
{
    public class WorkLocationImportResult
    {
        public int InsertedCount { get; set; }
        public List<string> SkippedDuplicates { get; set; } = new();
    }
}
