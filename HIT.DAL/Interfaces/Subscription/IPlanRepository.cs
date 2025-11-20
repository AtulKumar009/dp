using HIT.DAL.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Subscription
{
    public interface IPlanRepository
    {
        Task<Plan>CreatePlanAsync(Plan plan);
        Task<List<Plan>> GetAllPlansAsync();                 // ← List
        Task<List<Plan>> GetPlansByCompanyAsync(int? companyId); // ← List
        Task<Plan>UpdatePlanAsync(Plan plan , int planId);

    }
}
