using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.OT
{
    public class OTSlabDto
    {
        public int OTRateSlabId { get; set; }
        public decimal? MaxOTHours { get; set; }
        public decimal? RatePerHour { get; set; }
        public string? RateType { get; set; }           // Hourly / Fixed / Percentage
        public decimal? MultiplierValue { get; set; }   // 1x, 1.5x, 2x
        public string? OverflowHandlingType { get; set; }
    }
}
