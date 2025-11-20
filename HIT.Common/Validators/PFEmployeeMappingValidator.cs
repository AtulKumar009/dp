using HIT.Common.DTOs.PF;
using HIT.Common.Enums.PF;
using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Validators
{
    public static class PFEmployeeMappingValidator
    {


        public static void ValidateCreate(createPFEmployeeMappingRequest request, int companyId, string createdBy)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Request cannot be null.");

            if (request.EmployeeId <= 0)
                throw new ArgumentException("EmployeeId must be a valid positive number.");

            if (companyId <= 0)
                throw new ArgumentException("Invalid company context.");

            if (string.IsNullOrWhiteSpace(createdBy))
                throw new ArgumentException("CreatedBy is required.");

            // Only validate PF settings, overrides, and dates if employee is not opted out
            if (!request.IsOptedOut)
            {
                if (request.PFSettingsId <= 0)
                    throw new ArgumentException("PFSettingsId must be a valid positive number.");

                if (request.OverrideCalculationType == OverrideCalculationType.Percentage &&
                    (!request.OverridePercentage.HasValue || request.OverridePercentage < 0 || request.OverridePercentage > 100))
                {
                    throw new ArgumentException("OverridePercentage must be between 0 and 100 when calculation type is Percentage.");
                }

                if (request.OverrideCalculationType == OverrideCalculationType.Fixed &&
                    (!request.OverrideFixedAmount.HasValue || request.OverrideFixedAmount <= 0))
                {
                    throw new ArgumentException("OverrideFixedAmount must be provided and greater than 0 when calculation type is Fixed.");
                }

                // Date validation applies only for opted-in employees
                if (request.EffectiveFrom == default)
                    throw new ArgumentException("EffectiveFrom date is required.");

                if (request.EffectiveTo.HasValue && request.EffectiveTo < request.EffectiveFrom)
                    throw new ArgumentException("EffectiveTo cannot be earlier than EffectiveFrom.");
            }
        }

        public static void ValidateUpdate(PFEmployeeMapping entity)
        {
            if (entity.PFEmployeeMappingId <= 0)
                throw new ArgumentException("Invalid PFEmployeeMapping ID.");

            if (entity.EmployeeId <= 0)
                throw new ArgumentException("EmployeeId must be valid.");

            if (entity.PFSettingsId <= 0)
                throw new ArgumentException("PFSettingsId must be valid.");

            // Overrides
            if (entity.OverrideCalculationType == OverrideCalculationType.Percentage.ToString())
            {
                if (!entity.OverridePercentage.HasValue || entity.OverridePercentage < 0 || entity.OverridePercentage > 100)
                    throw new ArgumentException("OverridePercentage must be between 0 and 100 when calculation type is Percentage.");
            }

            if (entity.OverrideCalculationType == OverrideCalculationType.Fixed.ToString())
            {
                if (!entity.OverrideFixedAmount.HasValue || entity.OverrideFixedAmount <= 0)
                    throw new ArgumentException("OverrideFixedAmount must be provided and > 0 when calculation type is Fixed.");
            }

            // Dates
            if (entity.EffectiveFrom == default)
                throw new ArgumentException("EffectiveFrom date is required.");

            if (entity.EffectiveTo.HasValue && entity.EffectiveTo < entity.EffectiveFrom)
                throw new ArgumentException("EffectiveTo cannot be earlier than EffectiveFrom.");
        }

    }
}

