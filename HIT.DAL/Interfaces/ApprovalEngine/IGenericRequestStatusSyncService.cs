using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApprovalEngine
{
    public interface IGenericRequestStatusSyncService
    {
        Task SyncStatusAsync(int genericRequestId, int statusId, int requestTypeId);
    }
}
