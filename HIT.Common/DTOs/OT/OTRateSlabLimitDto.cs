using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.OT
{
    public class OTRateSlabLimitDto
    {
        public int? MaxOTHours;
        public decimal? MultiplierValue;
        public string? OverflowHandlingType;

        public double MaxDailyHours { get; set; }    // Maximum OT hours allowed per day
        public decimal MaxDailyAmount { get; set; }  // Maximum OT amount allowed per day
        public decimal RatePerHour { get; set; }     // Base rate per hour
        public string RateType { get; set; }         // Fixed / Percentage / etc.
        public string Notes { get; set; }            // Optional description or remarks
    }
}
