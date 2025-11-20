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
    public static class PFSettingsValidator
    {
        public static void ValidateCreate(createPFSettingsRequest request, int companyId, string createdBy)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Request cannot be null.");

            if (companyId <= 0)
                throw new ArgumentException("Invalid CompanyId.");

            if (string.IsNullOrWhiteSpace(createdBy))
                throw new ArgumentException("CreatedBy is required.");

            // Validate enums
            if (!Enum.IsDefined(typeof(CalculationType), request.CalculationType))
                throw new ArgumentException("Invalid CalculationType.");

            if (!Enum.IsDefined(typeof(AppliesOn), request.AppliesOn))
                throw new ArgumentException("Invalid AppliesOn.");

            if (!Enum.IsDefined(typeof(RoundingMethod), request.RoundingMethod))
                throw new ArgumentException("Invalid RoundingMethod.");

            // Validate contribution values
            if (request.CalculationType == CalculationType.Percentage)
            {
                if (request.Percentage == null || request.Percentage <= 0 || request.Percentage > 100)
                    throw new ArgumentException("Percentage must be between 0 and 100 for Percentage type.");
            }
            else if (request.CalculationType == CalculationType.Fixed)
            {
                if (request.FixedAmount == null || request.FixedAmount <= 0)
                    throw new ArgumentException("FixedAmount must be greater than 0 for Fixed type.");
            }

            // Validate salary components
            if (request.AppliesOn == AppliesOn.CustomFormula && string.IsNullOrWhiteSpace(request.CustomFormula))
                throw new ArgumentException("CustomFormula is required for AppliesOn CustomFormula.");

            // Validate contribution splits
            if (request.EmployeeShare < 0)
                throw new ArgumentException("EmployeeShare cannot be negative.");
            if (request.EmployerShare < 0)
                throw new ArgumentException("EmployerShare cannot be negative.");

            // Validate wage limit
            if (request.IsRestrictedToWageLimit && (request.WageLimit == null || request.WageLimit <= 0))
                throw new ArgumentException("WageLimit must be set and > 0 when IsRestrictedToWageLimit is true.");

            // Validate minimum service months
            if (request.MinServiceMonths != null && request.MinServiceMonths < 0)
                throw new ArgumentException("MinServiceMonths cannot be negative.");

            // Validate effective dates
            if (request.EffectiveTo != null && request.EffectiveTo <= request.EffectiveFrom)
                throw new ArgumentException("EffectiveTo must be greater than EffectiveFrom.");

            // Optionally, validate percentages sum for employer + employee <= 100
            decimal employeePercent = request.Percentage ?? 0;
            decimal employerPercent = request.EmployerShare; // assume fixed for now
            if (request.CalculationType == CalculationType.Percentage && employeePercent + employerPercent > 100)
                throw new ArgumentException("Sum of EmployeeShare and EmployerShare percentage cannot exceed 100.");

            // Additional checks can be added here, e.g., VPF rules, EPS/EPF splits, etc.
        }

        // You can also add ValidateUpdate, ValidateDelete, etc. for other operations
        public static void ValidateUpdate(PFSettings entity)
        {
            if (entity.CalculationType == CalculationType.Percentage.ToString())
            {
                if (!entity.Percentage.HasValue)
                    throw new ArgumentException("Percentage is required for Percentage type.");

                if (entity.Percentage < 0 || entity.Percentage > 100)
                    throw new ArgumentException("Percentage must be between 0 and 100 for Percentage type.");
            }
        }
    }
}
