using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

public static class ComponentNameMapper
{
    private static readonly Dictionary<string, string> _mapping =
        new(StringComparer.OrdinalIgnoreCase)
        {
            // Earnings
            { "BasicSalary", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.BasicSalary) },
            { "HRA", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.HRA) },
            { "ConveyanceAllowance", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.ConveyanceAllowance) },
            { "FixedAllowance", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.FixedAllowance) },
            { "Bonus", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.Bonus) },
            { "Arrears", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.Arrears) },
            { "OvertimeHours", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.OvertimeHours) },
            { "OvertimeRate", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.OvertimeRate) },
            { "LeaveEncashment", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.LeaveEncashment) },
            { "SpecialAllowance", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.SpecialAllowance) },

            // Deductions
            { "PFEmployee", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.PFEmployee) },
            { "ESICEmployee", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.ESICEmployee) },
            { "ProfessionalTax", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.ProfessionalTax) },
            { "TDS", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.TDS) },
            { "LoanRepayment", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.LoanRepayment) },
            { "OtherDeductions", nameof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto.OtherDeductions) }
        };

    public static string? MapToProperty(string componentName)
    {
        if (string.IsNullOrWhiteSpace(componentName))
            return null;

        // Normalize DB component to PascalCase
        string normalized = ToPascalCase(componentName.Trim());

        if (_mapping.TryGetValue(normalized, out var mapped))
        {
            Console.WriteLine($"[DEBUG] MapToProperty: '{componentName}' -> '{mapped}'");
            return mapped;
        }

        // fallback: check lowercase mapping
        var match = _mapping.FirstOrDefault(x => x.Key.Equals(normalized, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(match.Value))
        {
            Console.WriteLine($"[DEBUG] MapToProperty fallback-insensitive: '{componentName}' -> '{match.Value}'");
            return match.Value;
        }

        Console.WriteLine($"[DEBUG] MapToProperty fallback: '{componentName}' -> '{normalized}'");
        return normalized;
    }
    private static string ToPascalCase(string input)
    {
        var words = Regex.Split(input, @"[_\- ]+|(?<!^)(?=[A-Z])");
        return string.Concat(words
            .Where(w => !string.IsNullOrEmpty(w))
            .Select(w =>
            {
                var upper = w.ToUpperInvariant();
                // Preserve common acronyms
                return upper is "HRA" or "TDS" or "PF" or "ESIC" ? upper
                    : char.ToUpper(w[0], CultureInfo.InvariantCulture) + w.Substring(1).ToLower();
            }));
    }
}

public static class SalaryMapper
{
    // Maps DTO -> Entity using enabled components and reflection
    public static HIT.DAL.Models.SalaryEntity ToEntity(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto dto, HashSet<string> enabled, int companyId, int userId)
    {
        var entity = new HIT.DAL.Models.SalaryEntity
        {
            EmployeeId = dto.EmployeeId,
            Month = dto.Month,
            Year = dto.Year,
            EmployeeCategory = dto.EmployeeCategory,
            CompanyId = companyId,
            AbsentDays = dto.AbsentDays,
            TotalWorkingDays = dto.TotalWorkingDays,
            Status = dto.Status,
            PaymentDate = dto.PaymentDate,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        var dtoProps = typeof(HIT.Common.DTOs.Salary.SalaryDetailsRequestDto)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?));

        foreach (var prop in dtoProps)
        {
            var isEnabled = enabled.Contains(prop.Name) || prop.Name == "PFEmployee"; // PFEmployee mandatory
            var value = isEnabled ? (decimal?)prop.GetValue(dto) ?? 0m : 0m;
            var entityProp = entity.GetType().GetProperty(prop.Name);
            if (entityProp != null)
                entityProp.SetValue(entity, value);
        }

        // Auto-calculate computed fields
        entity.OvertimeAmount = entity.OvertimeHours * entity.OvertimeRate;
        entity.GrossEarnings = (entity.BasicSalary + entity.HRA + entity.ConveyanceAllowance + entity.FixedAllowance +
                                entity.Bonus + entity.Arrears + entity.OvertimeAmount + entity.LeaveEncashment +
                                entity.SpecialAllowance);
        entity.TotalDeductions = entity.PFEmployee + entity.ESICEmployee + entity.ProfessionalTax + entity.TDS +
                                 entity.LoanRepayment + entity.OtherDeductions;
        entity.NetSalary = entity.GrossEarnings - entity.TotalDeductions;
        entity.CTC = entity.GrossEarnings;

        return entity;
    }

    // Maps Entity -> Response DTO
    public static HIT.Common.DTOs.Salary.SalaryDetailsResponseDto ToResponse(HIT.DAL.Models.SalaryEntity entity, List<string>? ignoredComponents = null)
    {
        var dto = new HIT.Common.DTOs.Salary.SalaryDetailsResponseDto
        {
            SalaryId = entity.SalaryId,
            EmployeeId = entity.EmployeeId,
            Month = entity.Month,
            Year = entity.Year,
            EmployeeCategory = entity.EmployeeCategory,
            AbsentDays = entity.AbsentDays,
            TotalWorkingDays = entity.TotalWorkingDays,
            Status = entity.Status,
            PaymentDate = entity.PaymentDate,
            GrossEarnings = entity.GrossEarnings,
            TotalDeductions = entity.TotalDeductions,
            NetSalary = entity.NetSalary,
            CTC = entity.CTC,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? DateTime.MinValue,
            IgnoredComponents = ignoredComponents,
            CreatedBy = entity.CreatedBy
        };

        var entityProps = typeof(HIT.DAL.Models.SalaryEntity)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?));

        foreach (var prop in entityProps)
        {
            var dtoProp = dto.GetType().GetProperty(prop.Name);
            if (dtoProp != null)
            {
                dtoProp.SetValue(dto, prop.GetValue(entity));
            }
        }

        return dto;
    }
}
