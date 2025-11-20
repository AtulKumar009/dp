using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class ReportCache
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string CacheKey { get; set; }               // Unique key for this cache entry (based on report/filters)
        public string Data { get; set; }                   // Cached report data (often JSON)
        public DateTime CachedAt { get; set; }             // When cache was created
        public int DurationSeconds { get; set; }           // How long cache entry should live
    }

}
