using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ESI
{
    public class ESIPaymentTransaction
    {
        public int PaymentId { get; set; }
        public int CompanyId { get; set; } // FK -> CompanyMaster

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal TotalEmployeeContribution { get; set; }
        public decimal TotalEmployerContribution { get; set; }
        public decimal GrandTotal { get; set; }

        public string TRRN { get; set; } // ESIC Transaction Reference Number
        public DateTime PaymentDate { get; set; }

        // Audit fields
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
