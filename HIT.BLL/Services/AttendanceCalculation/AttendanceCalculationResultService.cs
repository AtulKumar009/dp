using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.Common.DTOs.AttendanceCalculation;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Models.AttendanceCalculation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.AttendanceCalculation
{
    public class AttendanceCalculationResultService : IAttendanceCalculationResultService
    {
        private readonly IAttendanceCalculationResultRepository _attendanceCalculationResultRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IAttendanceRecordRepository _attendanceRecordRepository;

        public AttendanceCalculationResultService(
            IAttendanceCalculationResultRepository attendanceCalculationResultRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IAttendanceRecordRepository attendanceRecordRepository)
        {
            _attendanceCalculationResultRepository = attendanceCalculationResultRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _attendanceRecordRepository = attendanceRecordRepository;
        }

        public async Task<int> CreateAttendanceCalculationResultAsync(AttendanceCalculationRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                var startDate = request.StartDate.Date;
                var endDate = request.EndDate.Date.AddDays(1).AddTicks(-1);

                var records = await _attendanceRecordRepository
    .GetAttendanceRecordsByEmployeeAndDateRangeWithSegmentsAsync(
        request.EmployeeId, request.StartDate, request.EndDate, companyId);

                if (records == null || !records.Any())
                    throw new Exception("No attendance records found for this period");

                // Map records into DAL entity per-day details
                var perDayDetailsDAL = records
                    .GroupBy(r => r.AttendanceDate.Date)
                    .Select(g =>
                    {
                        var record = g.First();
                        return new AttendanceCalculationPerDay
                        {
                            Date = record.AttendanceDate.Date,
                            InTime = record.InTime,
                            OutTime = record.OutTime,
                            TotalHoursWorked = g.Sum(x => x.TotalHoursWorked ?? 0),
                            LateMinutes = g.Sum(x => x.ShiftSegments?.Sum(s => s.LateMinutes) ?? 0),
                            EarlyLeaveMinutes = g.Sum(x => x.ShiftSegments?.Sum(s => s.EarlyLeaveMinutes) ?? 0),
                            OTMinutes = g.Sum(x => x.ShiftSegments?.Sum(s => s.OTMinutes) ?? 0),
                            DeductionAmount = g.Sum(x => x.DeductionAmount ?? 0)
                        };
                    })
                    .OrderBy(d => d.Date)
                    .ToList();

                // Aggregate totals
                var calculationResult = new AttendanceCalculationResult
                {
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    TotalHoursWorked = perDayDetailsDAL.Sum(d => d.TotalHoursWorked),
                    TotalLateMinutes = perDayDetailsDAL.Sum(d => d.LateMinutes),
                    TotalEarlyLeaveMinutes = perDayDetailsDAL.Sum(d => d.EarlyLeaveMinutes),
                    TotalOTMinutes = perDayDetailsDAL.Sum(d => d.OTMinutes),
                    TotalDeductionAmount = perDayDetailsDAL.Sum(d => d.DeductionAmount),
                    PerDayDetails = perDayDetailsDAL, // ✅ DAL entities, not DTOs
                    ProcessedBy = userId,
                    ProcessedOn = DateTime.UtcNow
                };

                return await _attendanceCalculationResultRepository.CreateAttendanceCalculationResultAsync(calculationResult);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[CreateAttendanceCalculationResultAsync] ERROR:");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"InnerException: {ex.InnerException.Message}");
                    Console.WriteLine($"InnerStackTrace: {ex.InnerException.StackTrace}");
                }

                throw new Exception("Failed to create attendance calculation result", ex);
            }
        }

        public async Task<AttendanceCalculationResponse> GetAttendanceCalculationResultByIdAsync(int attendanceCalculationResultId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var result = await _attendanceCalculationResultRepository
                    .GetAttendanceCalculationResultById(attendanceCalculationResultId, companyId);

                if (result == null)
                    throw new KeyNotFoundException($"AttendanceCalculationResult with ID {attendanceCalculationResultId} not found.");

                return MapToResponse(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendanceCalculationResultByIdAsync] ERROR: {ex.Message}");
                throw new Exception("Failed to fetch attendance calculation result", ex);
            }
        }
       public async  Task<AttendanceCalculationResponse> GetAttendanceCalculationResultByEmployeeIdAsync(int EmployeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var result = await _attendanceCalculationResultRepository.GetAttendanceCalculationResultByEmployeeIdId(EmployeeId, companyId);
                if (result == null)
                    throw new KeyNotFoundException($"AttendanceCalculationResult with ID {EmployeeId} not found.");

                return MapToResponse(result);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendanceCalculationResultByIdAsync] ERROR: {ex.Message}");
                throw new Exception("Failed to fetch attendance calculation result", ex);
            }
        }

        public async Task<IEnumerable<AttendanceCalculationResponse>> GetAllAttendanceCalculationResultsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var results = await _attendanceCalculationResultRepository
                    .GetAllAttendanceCalculationResult(companyId);

                return results.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllAttendanceCalculationResultsAsync] ERROR: {ex.Message}");
                throw new Exception("Failed to fetch all attendance calculation results", ex);
            }
        }

        private AttendanceCalculationResponse MapToResponse(AttendanceCalculationResult model)
        {
            return new AttendanceCalculationResponse
            {
                AttendanceCalculationResultID = model.AttendanceCalculationResultID,
                EmployeeId = model.EmployeeId,
                CompanyId = model.CompanyId,
                PerDayDetails = model.PerDayDetails.Select(d => new AttendanceCalculationPerDayDto
                {
                    Date = d.Date,
                    InTime = d.InTime,
                    OutTime = d.OutTime,
                    TotalHoursWorked = d.TotalHoursWorked,
                    LateMinutes = d.LateMinutes,
                    EarlyLeaveMinutes = d.EarlyLeaveMinutes,
                    OTMinutes = d.OTMinutes,
                    DeductionAmount = d.DeductionAmount
                }).ToList(),
                PaymentAdjustments = model.PaymentAdjustments ?? new List<PaymentAdjustment>(),
                LeaveAdjustments = model.LeaveAdjustments ?? new List<LeaveAdjustment>(),
                TotalLateMinutes = model.TotalLateMinutes,
                TotalEarlyLeaveMinutes = model.TotalEarlyLeaveMinutes,
                TotalOTMinutes = model.TotalOTMinutes,
                TotalWorkedHoursAdjusted = model.TotalWorkedHoursAdjusted,
                IsHalfDay = model.IsHalfDay,
                IsAbsent = model.IsAbsent
            };
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }
    }

   
}
