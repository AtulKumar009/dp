using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Employee;
using HIT.Common.DTOs.Attendance;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.EmployeeAdditional;
using HIT.DAL.Models.EmployeeEntity;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.IO;
using System.Data.SqlClient;

public class PersonalDetailsService : IPersonalDetailsService
{
    private readonly IPersonalDetailsRepository _repository;
    private readonly IEmployeeService _employeeService;
    private readonly IShiftService _shiftService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITokenHelper _tokenHelper;
    private readonly ILogger<PersonalDetailsService> _logger;

    public PersonalDetailsService(
        IPersonalDetailsRepository repository,
        IEmployeeService employeeService,
        IHttpContextAccessor httpContextAccessor,
        ITokenHelper tokenHelper,
        IShiftService shiftService,
        ILogger<PersonalDetailsService> logger)
    {
        _repository = repository;
        _employeeService = employeeService;
        _shiftService = shiftService;
        _httpContextAccessor = httpContextAccessor;
        _tokenHelper = tokenHelper;
        _logger = logger;
    }

    public async Task<bool> SavePersonalDetailsAsync(EmployeePersonalDetailsRequest request)
    {
        try
        {
            int companyid = GetCurrentCompanyId();
            var model = new EmployeePersonalDetails
            {
                EmployeeId = request.EmployeeId,
                DateOfBirth = request.DateOfBirth,
                FatherName = request.FatherName,
                PAN = request.PAN,
                DifferentlyAbledType = request.DifferentlyAbledType,
                PersonalEmailAddress = request.PersonalEmailAddress,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                City = request.City,
                State = request.State,
                PINCode = request.PINCode,
                CompanyId = companyid
            };

            var existing = await _repository.GetByEmployeeIdAsync(request.EmployeeId, companyid);
            return existing == null
                ? await _repository.AddAsync(model)
                : await _repository.UpdateAsync(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving personal details for EmployeeId {EmployeeId}", request.EmployeeId);
            throw;
        }
    }

    public async Task<bool> UpdatePersonalDetailsAsync(EmployeePersonalDetailsRequest request)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            _logger.LogInformation("Starting UpdatePersonalDetailsAsync for EmployeeId: {EmployeeId}, CompanyId: {CompanyId}", request.EmployeeId, companyId);

            // Check if record exists
            var existing = await _repository.GetByEmployeeIdAsync(request.EmployeeId, companyId);
            if (existing == null)
            {
                _logger.LogWarning("No personal details found for EmployeeId: {EmployeeId}, CompanyId: {CompanyId}", request.EmployeeId, companyId);
                throw new KeyNotFoundException($"Employee with ID {request.EmployeeId} not found for this company.");
            }

            // Build model with CompanyId included ✅
            var model = new EmployeePersonalDetails
            {
                EmployeeId = request.EmployeeId,
                DateOfBirth = request.DateOfBirth,
                FatherName = request.FatherName,
                PAN = request.PAN,
                DifferentlyAbledType = request.DifferentlyAbledType,
                PersonalEmailAddress = request.PersonalEmailAddress,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                City = request.City,
                State = request.State,
                PINCode = request.PINCode,
                CompanyId = companyId
            };

            var result = await _repository.UpdateAsync(model);
            if (!result)
            {
                _logger.LogWarning("Update operation affected 0 rows for EmployeeId: {EmployeeId}, CompanyId: {CompanyId}", request.EmployeeId, companyId);
                return false;
            }

            _logger.LogInformation("Personal details updated successfully for EmployeeId: {EmployeeId}, CompanyId: {CompanyId}", request.EmployeeId, companyId);
            return true;
        }
        catch (KeyNotFoundException knfEx)
        {
            _logger.LogWarning(knfEx, "Employee not found while updating personal details for EmployeeId: {EmployeeId}", request.EmployeeId);
            throw; // rethrow for controller to handle properly
        }
        catch (SqlException sqlEx)
        {
            _logger.LogError(sqlEx, "SQL error while updating personal details for EmployeeId: {EmployeeId}", request.EmployeeId);
            throw new Exception("Database error occurred while updating personal details.", sqlEx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while updating personal details for EmployeeId: {EmployeeId}", request.EmployeeId);
            throw;
        }
    }


    public async Task<EmployeePersonalDetailsResponse?> GetPersonalDetailsAsync(int employeeId)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            var model = await _repository.GetByEmployeeIdAsync(employeeId, companyId);
            if (model == null) return null;

            return new EmployeePersonalDetailsResponse
            {
                EmployeeId = model.EmployeeId,
                DateOfBirth = model.DateOfBirth,
                FatherName = model.FatherName,
                PAN = model.PAN,
                DifferentlyAbledType = model.DifferentlyAbledType,
                PersonalEmailAddress = model.PersonalEmailAddress,
                AddressLine1 = model.AddressLine1,
                AddressLine2 = model.AddressLine2,
                City = model.City,
                State = model.State,
                PINCode = model.PINCode,
                compnayId = model.CompanyId
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching personal details for EmployeeId {EmployeeId}", employeeId);
            throw;
        }
    }

    private int GetCurrentCompanyId()
    {
        try
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving CompanyId from token.");
            throw;
        }
    }

    public async Task<byte[]> ExportPersonalDetailsToExcelAsync()
    {
        try
        {
            var employees = await _employeeService.GetAllAsync();
            var personalDetailsList = await _repository.GetAllAsync(GetCurrentCompanyId());

            var exportList = personalDetailsList.Select(pd =>
            {
                var employee = employees.FirstOrDefault(e => e.Id == pd.EmployeeId);

                return new EmployeePersonalDetailsExcelDto
                {
                    EmployeeCode = employee?.EmployeeCode ?? "N/A",
                    FullName = employee?.FullName ?? "N/A",
                    DateOfBirth = pd.DateOfBirth,
                    FatherName = pd.FatherName,
                    PAN = pd.PAN,
                    DifferentlyAbledType = pd.DifferentlyAbledType,
                    PersonalEmailAddress = pd.PersonalEmailAddress,
                    AddressLine1 = pd.AddressLine1,
                    AddressLine2 = pd.AddressLine2,
                    City = pd.City,
                    State = pd.State,
                    PINCode = pd.PINCode
                };
            }).ToList();

            return ExcelHelper.ExportToExcel(exportList, "EmployeePersonalDetails");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting personal details to Excel.");
            throw;
        }
    }

    public async Task<bool> ImportPersonalDetailsFromExcelAsync(byte[] fileContent)
    {
        try
        {
            var companyId = GetCurrentCompanyId();
            using var stream = new MemoryStream(fileContent);
            var importList = ExcelHelper.ImportFromExcel<EmployeePersonalDetailsExcelDto>(stream);

            var employees = await _employeeService.GetAllAsync();
            var failedRows = new List<string>();

            foreach (var item in importList)
            {
                var employee = employees.FirstOrDefault(e => e.EmployeeCode == item.EmployeeCode);
                if (employee == null)
                {
                    failedRows.Add(item.EmployeeCode);
                    continue;
                }

                var model = new EmployeePersonalDetails
                {
                    EmployeeId = employee.Id,
                    DateOfBirth = item.DateOfBirth,
                    FatherName = item.FatherName,
                    PAN = item.PAN,
                    DifferentlyAbledType = item.DifferentlyAbledType,
                    PersonalEmailAddress = item.PersonalEmailAddress,
                    AddressLine1 = item.AddressLine1,
                    AddressLine2 = item.AddressLine2,
                    City = item.City,
                    State = item.State,
                    PINCode = item.PINCode,
                    CompanyId = companyId
                };

                var existing = await _repository.GetByEmployeeIdAsync(employee.Id, companyId);
                if (existing == null)
                    await _repository.AddAsync(model);
                else
                    await _repository.UpdateAsync(model);
            }

            if (failedRows.Any())
            {
                var failedStr = string.Join(", ", failedRows);
                throw new Exception($"The following EmployeeCodes were not found: {failedStr}");
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error importing personal details from Excel.");
            throw;
        }
    }
}
