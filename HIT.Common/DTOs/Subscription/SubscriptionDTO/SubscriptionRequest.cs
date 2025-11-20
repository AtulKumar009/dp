using HIT.DAL.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Subscription.SubscriptionDTO
{
    public class SubscriptionRequest
    {
        
        public int PlanId { get; set; }
        public bool IsOneTimePayment { get; set; }
        public string Currency { get; set; } = "INR";





        public bool IsTrial { get; set; } = false;

        // 🔗 Which modules this sub actually covers

        // 💰 For pricing calculation
       
      

        // 🧾 Billing details

    }
}
