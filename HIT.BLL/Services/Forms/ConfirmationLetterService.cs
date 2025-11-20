using HIT.BLL.DTOs.Forms;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class ConfirmationLetterService : IConfirmationLetterService
    {
        private readonly IConfirmationLetterRepository _confirmationLetterRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public ConfirmationLetterService(
            IConfirmationLetterRepository confirmationLetterRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper
        )
        {
            _confirmationLetterRepository = confirmationLetterRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        // 🔹 Extract CompanyId from JWT token
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        // 🔹 Extract UserId from JWT token (for CreatedBy)
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        // 🔹 Create Confirmation Letter
        public async Task<ConfirmationLetterResponse> CreateConfirmationLetterAsync(ConfirmationLetterRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // Basic validation
                if (request.EmployeeId <= 0)
                    throw new ArgumentException("EmployeeId is required and must be valid.");
                if (string.IsNullOrWhiteSpace(request.EmployeeName))
                    throw new ArgumentException("Employee name is required.");
                if (string.IsNullOrWhiteSpace(request.Designation))
                    throw new ArgumentException("Designation is required.");
                if (request.DateOfJoining == default)
                    throw new ArgumentException("Date of joining must be valid.");
                if (request.ConfirmationDate == default)
                    throw new ArgumentException("Confirmation date must be valid.");
                if (request.IssuedDate == default)
                    throw new ArgumentException("Issued date must be valid.");

                var confirmationLetter = new ConfirmationLetter
                {
                    EmployeeId = request.EmployeeId,
                    EmployeeName = request.EmployeeName,
                    Designation = request.Designation,
                    Department = request.Department,
                    DateOfJoining = request.DateOfJoining,
                    ConfirmationDate = request.ConfirmationDate,
                    EmploymentType = request.EmploymentType,
                    Remarks = request.Remarks,
                    IssuedDate = request.IssuedDate,
                    AuthorizedBy = request.AuthorizedBy,
                    CompanyId = companyId,
                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow
                };

                int confirmationId = await _confirmationLetterRepository.CreateConfirmationLetterAsync(confirmationLetter);
                confirmationLetter.ConfirmationId = confirmationId;

                return MapToResponse(confirmationLetter);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateConfirmationLetterAsync failed: " + ex.Message);
                throw;
            }
        }

        // 🔹 Get Confirmation Letter by ID
        public async Task<ConfirmationLetterResponse?> GetConfirmationLetterByIdAsync(int confirmationId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var letter = await _confirmationLetterRepository.GetConfirmationLetterByIdAsync(confirmationId, companyId);
                if (letter == null) return null;

                return MapToResponse(letter);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetConfirmationLetterByIdAsync failed: " + ex.Message);
                throw;
            }
        }

        // 🔹 Get all Confirmation Letters for the company
        public async Task<List<ConfirmationLetterResponse>> GetAllConfirmationLettersAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var letters = await _confirmationLetterRepository.GetAllConfirmationLettersAsync(companyId);

                return letters.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllConfirmationLettersAsync failed: " + ex.Message);
                throw;
            }
        }

        // 🔹 Mapper: Entity → Response DTO
        private ConfirmationLetterResponse MapToResponse(ConfirmationLetter entity)
        {
            return new ConfirmationLetterResponse
            {
                ConfirmationId = entity.ConfirmationId,
                EmployeeId = entity.EmployeeId,
                EmployeeName = entity.EmployeeName,
                Designation = entity.Designation,
                Department = entity.Department,
                DateOfJoining = entity.DateOfJoining,
                ConfirmationDate = entity.ConfirmationDate,
                EmploymentType = entity.EmploymentType,
                Remarks = entity.Remarks,
                IssuedDate = entity.IssuedDate,
                AuthorizedBy = entity.AuthorizedBy,
                CompanyId = entity.CompanyId,
                CompanyName = entity.CompanyName,
                CreatedBy = entity.CreatedBy,
                CreatedOn = entity.CreatedOn,
                UpdatedBy = entity.UpdatedBy,
                UpdatedOn = entity.UpdatedOn
            };
        }
    }
}
