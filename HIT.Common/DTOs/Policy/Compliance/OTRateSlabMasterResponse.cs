using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Compliance
{
    public class OTRateSlabMasterResponse
    {
        public int OTRateSlabId { get; set; }
        public int ComplianceId { get; set; }
        public decimal FromHours { get; set; }
        public decimal ToHours { get; set; }
        public decimal RatePerHour { get; set; }
        public string RateType { get; set; }
        public decimal? MultiplierValue { get; set; }
        public int? GraceMinutesBeforeOT { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public int PaymentAdjustmentId { get; set; }                  // PK

        public decimal? MaxOTHours { get; set; }
        public string? OverflowHandlingType { get; set; }
        public int? OverflowPolicyId { get; set; }
        public string? OverflowFormula { get; set; }
        public bool IncludeOverflowInPayroll { get; set; }
        public string CalculationFormula { get; set; }
        public string AdditionalMetadataJson { get; set; }
        public bool IsEnabled { get; set; }
        public string Notes { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int CompanyId { get; set; }
    }
    }

