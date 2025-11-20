using HIT.Common.DTOs.Subscription.PlanModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Subscription.PlanModelInterface
{
    public interface IPlanService
    {
        Task<PlanResponse> CreatePlanResposne(PlanRequest planRequest, bool isGlobal = true);
        Task<List<PlanResponse>> GetAllPlansAsync();
        Task<List<PlanResponse>> GetPlansByPlanIdAsync(int PlanId);
        Task<PlanResponse> UpdatePlanAsync(int planId, PlanRequest planRequest);
    }
}
