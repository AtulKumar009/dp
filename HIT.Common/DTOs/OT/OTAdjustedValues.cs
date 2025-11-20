using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.OT
{
    public class OTAdjustedValues
    {

        public double OTHours { get; set; }
        public decimal OTAmount { get; set; }
        public decimal? MaxOTHours { get; set; }     // Max allowed OT hours for the day
        public decimal? MaxOTAmount { get; set; }    // Max allowed OT amount for the day
        public string OTRateType { get; set; }       // Fixed / Percentage / etc.
        public string Notes { get; set; }            // Optional notes from policy/slab
        public decimal OTMultiplier { get; set; }
        public decimal? OverflowAmount { get; set; }


    }
}
