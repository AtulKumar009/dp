using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class ReportSchedule
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }                 // Multi-tenant support
        public int ReportDefinitionId { get; set; }        // FK to report
        public string ScheduleName { get; set; }           // For easy management/audit
        public string Frequency { get; set; }
        public DateTime NextRunUtc { get; set; }           // When to run report next
        public DateTime? LastRunUtc { get; set; }          // Last time this ran
        public string CronExpression { get; set; }         // For custom complex schedules
        public List<string> Recipients { get; set; }       // Emails to send report to
        public string EmailSubject { get; set; }           // Subject line for email
        public string EmailBodyTemplate { get; set; }      // Custom/template body
        public Dictionary<string, object> Parameters { get; set; } // Parameters/filters for this run
        public bool IsActive { get; set; }                 // Used for pausing/disabling schedule
    }


}
