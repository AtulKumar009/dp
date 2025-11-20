using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Compliance
{
    public class ComplianceService : IComplianceService
    {
        private readonly IComplianceRepository _complianceRepository;

        public ComplianceService(IComplianceRepository complianceRepository)
        {
            _complianceRepository = complianceRepository;
        }

        public async Task<ComplianceResponseDTO> CreateComplianceAsync(ComplianceRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.ComplianceName))
                throw new ArgumentException("Compliance name is required.");

            if (string.IsNullOrWhiteSpace(request.CreatedBy))
                throw new ArgumentException("CreatedBy is required.");

            var model = new ComplianceMaster
            {
                ComplianceName = request.ComplianceName,
                ComplianceCode = request.ComplianceCode,
                IsEnabled = request.IsEnabled,
                Description = request.Description,
                CreatedBy = request.CreatedBy,
                ApplicableStates = request.ApplicableStates,
                RuleCount = request.RuleCount,
                Status = request.Status
            };

            var complianceId = await _complianceRepository.CreateComplianceAsync(model);

            return new ComplianceResponseDTO
            {
                ComplianceId = complianceId,
                ComplianceName = request.ComplianceName,
                ComplianceCode = request.ComplianceCode,
                IsEnabled = request.IsEnabled,
                Description = request.Description,
                ApplicableStates = request.ApplicableStates,
                RuleCount = request.RuleCount,
                Status = request.Status
            };
        }

        public async Task<ComplianceResponseDTO> UpdateComplianceAsync(int id, ComplianceRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.ComplianceName))
                throw new ArgumentException("Compliance name is required.");

            if (string.IsNullOrWhiteSpace(request.CreatedBy))
                throw new ArgumentException("ModifiedBy is required.");

            var model = new ComplianceMaster
            {
                ComplianceName = request.ComplianceName,
                ComplianceCode = request.ComplianceCode,
                IsEnabled = request.IsEnabled,
                Description = request.Description,
                UpdatedBy = request.CreatedBy,
                UpdatedDate = DateTime.UtcNow,
                ApplicableStates = request.ApplicableStates,
                RuleCount = request.RuleCount,
                Status = request.Status
            };

            var rowsAffected = await _complianceRepository.UpdateComplianceAsync(id, model);

            if (rowsAffected == 0)
                throw new InvalidOperationException("Update failed or Compliance ID not found.");

            return new ComplianceResponseDTO
            {
                ComplianceId = id,
                ComplianceName = model.ComplianceName,
                ComplianceCode = model.ComplianceCode,
                IsEnabled = model.IsEnabled,
                Description = model.Description,
                ApplicableStates = model.ApplicableStates,
                RuleCount = model.RuleCount,
                Status = model.Status
            };
        }

        public async Task<int> DeleteComplianceAsync(int id, string updatedBy)
        {
            if (id <= 0)
                return -99;

            if (string.IsNullOrWhiteSpace(updatedBy))
                return -98;

            return await _complianceRepository.DeleteComplianceAsync(id, updatedBy);
        }

        public async Task<ComplianceResponseDTO?> GetComplianceByIdAsync(int complianceId)
        {
            if (complianceId <= 0)
                throw new ArgumentException("Invalid Compliance ID.");

            var compliance = await _complianceRepository.GetComplianceByIdAsync(complianceId);

            if (compliance == null)
                return null;

            return new ComplianceResponseDTO
            {
                ComplianceId = compliance.ComplianceId,
                ComplianceName = compliance.ComplianceName,
                ComplianceCode = compliance.ComplianceCode,
                IsEnabled = compliance.IsEnabled,
                Description = compliance.Description,
                ApplicableStates = compliance.ApplicableStates,
                RuleCount = compliance.RuleCount,
                Status = compliance.Status,
                IsDeleted = compliance.IsDeleted
            };
        }

        public async Task<IEnumerable<ComplianceResponseDTO>> GetAllCompliancesAsync()
        {
            var result = await _complianceRepository.GetAllCompliancesAsync();

            return result.Select(compliance => new ComplianceResponseDTO
            {
                ComplianceId = compliance.ComplianceId,
                ComplianceName = compliance.ComplianceName,
                ComplianceCode = compliance.ComplianceCode,
                IsEnabled = compliance.IsEnabled,
                Description = compliance.Description,
                ApplicableStates = compliance.ApplicableStates,
                RuleCount = compliance.RuleCount,
                Status = compliance.Status,
                IsDeleted = compliance.IsDeleted
            });
        }
    }
}
