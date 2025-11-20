using HIT.DAL.Models.OD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.OD
{
    public interface IOnDutyRepository
    {

        Task<OnDuty?> GetonDutyById(int onDutyId , int companyId);
        Task<List<OnDuty>> GetAllOnDutyAsync(int compnayId);
        Task<int> CreateOnDutyAsync(OnDuty onDuty);
        Task<IEnumerable<int>> GetApproversByOnDutyIdAsync(int onDutyId);
        Task UpdateOnDutyStatusByGenericRequestIdAsync(int genericRequestId, int statusId);
        Task UpdateOnDutyStatusAsync(int onDutyId, int statusId);


    }
}
