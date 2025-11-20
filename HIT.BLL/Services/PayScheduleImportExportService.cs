using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.BLL.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;

namespace HIT.BLL.Services
{
    public class PayScheduleImportExportService : ImportExportService<PaySchedule>, IPayScheduleImportExportService
    {
        public PayScheduleImportExportService(IRepository<PaySchedule> repo) : base(repo) { }
    }

    public interface IPayScheduleImportExportService : IImportExportService<PaySchedule> { }
}
