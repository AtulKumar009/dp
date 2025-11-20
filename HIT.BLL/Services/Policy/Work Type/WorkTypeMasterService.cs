using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Work_Type
{
    public class WorkTypeMasterService : IWorkTypeMasterService
    {
        private readonly IWorkTypeMasterRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public WorkTypeMasterService(
            IWorkTypeMasterRepository repository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;

            Debug.WriteLine("🧩 [DEBUG] WorkTypeMasterService initialized successfully.");
            Console.WriteLine("🧩 [CONSOLE] WorkTypeMasterService initialized successfully.");
        }

        private int GetCurrentCompanyId()
        {
            Debug.WriteLine("🧠 [DEBUG] Fetching company ID from token...");
            Console.WriteLine("🧠 [CONSOLE] Fetching company ID from token...");

            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            if (!companyId.HasValue)
            {
                Debug.WriteLine("❌ [DEBUG] Company ID missing from token/context!");
                Console.WriteLine("❌ [CONSOLE] Company ID missing from token/context!");
                Debugger.Break();
                throw new UnauthorizedAccessException("Company context missing");
            }

            Debug.WriteLine($"✅ [DEBUG] Company ID: {companyId.Value}");
            Console.WriteLine($"✅ [CONSOLE] Company ID: {companyId.Value}");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            Debug.WriteLine("🧠 [DEBUG] Fetching user ID from claims...");
            Console.WriteLine("🧠 [CONSOLE] Fetching user ID from claims...");

            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                Debug.WriteLine("❌ [DEBUG] Invalid or missing user ID claim!");
                Console.WriteLine("❌ [CONSOLE] Invalid or missing user ID claim!");
                Debugger.Break();
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            }

            Debug.WriteLine($"✅ [DEBUG] User ID: {userId}");
            Console.WriteLine($"✅ [CONSOLE] User ID: {userId}");
            return userId;
        }

        public async Task<WorkTypeMasterResponse> CreateWorkTypeAsync(WorkTypeMasterRequest workType)
        {
            Debug.WriteLine("🚀 [DEBUG] CreateWorkTypeAsync() called");
            Console.WriteLine("🚀 [CONSOLE] CreateWorkTypeAsync() called");

            try
            {
                var model = MapRequestToModel(workType);
                Debug.WriteLine($"🧠 [DEBUG] Mapping successful for WorkType: {workType.WorkTypeName}");
                Console.WriteLine($"🧠 [CONSOLE] Mapping successful for WorkType: {workType.WorkTypeName}");

                var newId = await _repository.AddWorkTypeMasterAsync(model);

                Debug.WriteLine($"✅ [DEBUG] WorkType created with ID: {newId}");
                Console.WriteLine($"✅ [CONSOLE] WorkType created with ID: {newId}");

                return MapModelToResponse(model, newId);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] Error in CreateWorkTypeAsync: {ex.Message}");
                Console.WriteLine($"❌ [CONSOLE] Error in CreateWorkTypeAsync: {ex.Message}");
                Debugger.Break();
                throw;
            }
        }

        public async Task<IEnumerable<WorkTypeMasterResponse>> GetAllWorkTypesAsync()
        {
            Debug.WriteLine("🚀 [DEBUG] GetAllWorkTypesAsync() called");
            Console.WriteLine("🚀 [CONSOLE] GetAllWorkTypesAsync() called");

            try
            {
                int companyId = GetCurrentCompanyId();
                Debug.WriteLine($"📡 [DEBUG] Fetching all work types for companyId: {companyId}");
                Console.WriteLine($"📡 [CONSOLE] Fetching all work types for companyId: {companyId}");

                var list = await _repository.GetAllWorkTypesAsync(companyId);
                Debug.WriteLine($"✅ [DEBUG] {list.Count()} records fetched.");
                Console.WriteLine($"✅ [CONSOLE] {list.Count()} records fetched.");

                return list.Select(w => MapModelToResponse(w, w.WorkTypeId));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] Error in GetAllWorkTypesAsync: {ex.Message}");
                Console.WriteLine($"❌ [CONSOLE] Error in GetAllWorkTypesAsync: {ex.Message}");
                Debugger.Break();
                throw;
            }
        }

        public async Task<WorkTypeMasterResponse?> GetWorkTypeByIdAsync(int id)
        {
            Debug.WriteLine($"🚀 [DEBUG] GetWorkTypeByIdAsync({id}) called");
            Console.WriteLine($"🚀 [CONSOLE] GetWorkTypeByIdAsync({id}) called");

            try
            {
                int companyId = GetCurrentCompanyId();
                Debug.WriteLine($"📡 [DEBUG] Fetching WorkType by ID={id} for CompanyId={companyId}");
                Console.WriteLine($"📡 [CONSOLE] Fetching WorkType by ID={id} for CompanyId={companyId}");

                var model = await _repository.GetWorkTypeByIdAsync(id, companyId);

                if (model == null)
                {
                    Debug.WriteLine("⚠️ [DEBUG] No WorkType found with the given ID.");
                    Console.WriteLine("⚠️ [CONSOLE] No WorkType found with the given ID.");
                    return null;
                }

                Debug.WriteLine($"✅ [DEBUG] WorkType fetched: {model.WorkTypeName}");
                Console.WriteLine($"✅ [CONSOLE] WorkType fetched: {model.WorkTypeName}");

                return MapModelToResponse(model, model.WorkTypeId);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] Error in GetWorkTypeByIdAsync: {ex.Message}");
                Console.WriteLine($"❌ [CONSOLE] Error in GetWorkTypeByIdAsync: {ex.Message}");
                Debugger.Break();
                throw;
            }
        }

        public async Task<bool> UpdateWorkTypeAsync(int id, WorkTypeMasterRequest request)
        {
            Debug.WriteLine($"🚀 [DEBUG] UpdateWorkTypeAsync({id}) called");
            Console.WriteLine($"🚀 [CONSOLE] UpdateWorkTypeAsync({id}) called");

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                var model = MapRequestToModel(request);
                model.WorkTypeId = id;
                model.UpdatedAt = DateTime.UtcNow;
                model.UpdatedBy = userId;

                Debug.WriteLine($"🧠 [DEBUG] Updating WorkType ID {id} by User {userId}");
                Console.WriteLine($"🧠 [CONSOLE] Updating WorkType ID {id} by User {userId}");

                var result = await _repository.UpdateWorkTypeAsync(model);

                if (result)
                {
                    Debug.WriteLine($"✅ [DEBUG] WorkType ID {id} updated successfully.");
                    Console.WriteLine($"✅ [CONSOLE] WorkType ID {id} updated successfully.");
                }
                else
                {
                    Debug.WriteLine($"⚠️ [DEBUG] Failed to update WorkType ID {id}.");
                    Console.WriteLine($"⚠️ [CONSOLE] Failed to update WorkType ID {id}.");
                }

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] Error in UpdateWorkTypeAsync: {ex.Message}");
                Console.WriteLine($"❌ [CONSOLE] Error in UpdateWorkTypeAsync: {ex.Message}");
                Debugger.Break();
                throw;
            }
        }

        private WorkTypeMaster MapRequestToModel(WorkTypeMasterRequest request)
        {
            Debug.WriteLine("🧩 [DEBUG] Mapping WorkTypeMasterRequest to WorkTypeMaster model...");
            Console.WriteLine("🧩 [CONSOLE] Mapping WorkTypeMasterRequest to WorkTypeMaster model...");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var model = new WorkTypeMaster
            {
                WorkTypeName = request.WorkTypeName,
                Description = request.Description,
                CategoryId = request.CategoryId,
                EmploymentTypeId = request.EmploymentTypeId,
                WorkNatureId = request.WorkNatureId,
                ShiftId = request.ShiftId,
                WorkHoursPerDay = request.WorkHoursPerDay,
                BreakHours = request.BreakHours,
                OvertimeApplicable = request.OvertimeApplicable,
                OTRateSlabId = request.OTRateSlabId,
                WeekendPolicyId = request.WeekendPolicyId,
                PayScheduleId = request.PayScheduleId,
                MinWageRate = request.MinWageRate,
                IsPieceRateApplicable = request.IsPieceRateApplicable,
                PieceRateFormulaId = request.PieceRateFormulaId,
                ComplianceGroupId = request.ComplianceGroupId,
                UnionApplicable = request.UnionApplicable,
                FactoryActCoverage = request.FactoryActCoverage,
                PFApplicable = request.PFApplicable,
                ESIApplicable = request.ESIApplicable,
                LeavePolicyId = request.LeavePolicyId,
                IsActive = true,
                CreatedBy = userId,
                CompanyId = companyId,
                CreatedAt = DateTime.UtcNow
            };

            Debug.WriteLine($"✅ [DEBUG] Model mapping complete for WorkType: {model.WorkTypeName}");
            Console.WriteLine($"✅ [CONSOLE] Model mapping complete for WorkType: {model.WorkTypeName}");
            return model;
        }

        private WorkTypeMasterResponse MapModelToResponse(WorkTypeMaster model, int id)
        {
            Debug.WriteLine($"🧠 [DEBUG] Mapping WorkTypeMaster model to response object (ID={id})");
            Console.WriteLine($"🧠 [CONSOLE] Mapping WorkTypeMaster model to response object (ID={id})");

            return new WorkTypeMasterResponse
            {
                WorkTypeId = id,
                WorkTypeName = model.WorkTypeName,
                Description = model.Description,
                CategoryId = model.CategoryId,
                EmploymentTypeId = model.EmploymentTypeId,
                WorkNatureId = model.WorkNatureId,
                ShiftId = model.ShiftId,
                WorkHoursPerDay = model.WorkHoursPerDay,
                BreakHours = model.BreakHours,
                OvertimeApplicable = model.OvertimeApplicable,
                OTRateSlabId = model.OTRateSlabId,
                WeekendPolicyId = model.WeekendPolicyId,
                PayScheduleId = model.PayScheduleId,
                MinWageRate = model.MinWageRate,
                IsPieceRateApplicable = model.IsPieceRateApplicable,
                PieceRateFormulaId = model.PieceRateFormulaId,
                ComplianceGroupId = model.ComplianceGroupId,
                UnionApplicable = model.UnionApplicable,
                FactoryActCoverage = model.FactoryActCoverage,
                PFApplicable = model.PFApplicable,
                ESIApplicable = model.ESIApplicable,
                LeavePolicyId = model.LeavePolicyId,
                IsActive = model.IsActive,
                CreatedBy = model.CreatedBy,
                CreatedAt = model.CreatedAt,
                CompanyId = model.CompanyId,
                UpdatedBy = model.UpdatedBy,
                UpdatedAt = model.UpdatedAt
            };
        }
    }
}
