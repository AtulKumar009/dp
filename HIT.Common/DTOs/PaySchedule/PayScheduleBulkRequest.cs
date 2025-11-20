using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PaySchedule
{
    public class PayScheduleBulkRequest
    {
        public List<PayScheduleRequest> PaySchedules { get; set; } = new();
    }
}
