using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type.EmployeeWorkTypeImportExport;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using HIT.DAL.Repositories.Policy.Work_Type;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Work_Type
{
    public class EmployeeWorkTypeService : IEmployeeWorkTypeService
    {
        private readonly IEmployeeWorkTypeRepository _repository;
        private readonly ICategoryService _categoryService;
        private readonly IWorkNatureMasterService _workNatureMasterService;
        private readonly IEmploymentTypeMasterService _employmentTypeMasterService; 
        private readonly IWorkTypeMasterService _workTypeMasterService;
        private readonly IEmployeeService _employeeService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<EmployeeWorkTypeService> _logger;

        public EmployeeWorkTypeService(
            IEmployeeWorkTypeRepository repository,
            IHttpContextAccessor httpContextAccessor,
            ICategoryService categoryService,
            IWorkNatureMasterService workNatureMasterService,
            IEmploymentTypeMasterService employmentTypeMasterService,
            IWorkTypeMasterService workTypeMasterService,
            IEmployeeService employeeService,
            ITokenHelper tokenHelper,
            ILogger<EmployeeWorkTypeService> logger)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _categoryService = categoryService;
            _workNatureMasterService = workNatureMasterService;
            _employmentTypeMasterService = employmentTypeMasterService;
            _workTypeMasterService = workTypeMasterService;
            _employeeService = employeeService;
            _logger = logger;
        }


        // ===============================================
        // 🔹 CREATE
        // ===============================================
        public async Task<EmployeeWorkTypeResponse> CreateAsync(EmployeeWorkTypeRequest request)
        {
            if (request == null)
                throw new PolicyException("Invalid request. Please provide valid payload.");

            ValidateCreateRequest(request);

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var model = new EmployeeWorkType
                {
                    EmployeeId = request.EmployeeId,
                    WorkTypeId = request.WorkTypeId,
                    CategoryId = request.CategoryId,
                    WorkNatureId = request.WorkNatureId,
                    EmploymentTypeId = request.EmploymentTypeId,
                    EffectiveFrom = request.EffectiveFrom,
                    EffectiveTo = request.EffectiveTo,
                    CompanyId = companyId,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                // Repository returns the FULL model (with the new ID assigned)
                var created = await _repository.CreateAsync(model);

                if (created == null || created.EmployeeWorkTypeId <= 0)
                    throw new PolicyException("Failed to create Employee Work Type.");

                // Fetch saved data from DB
                var savedEntity = await _repository.GetByIdAsync(
                    created.EmployeeWorkTypeId,
                    companyId
                );

                if (savedEntity == null)
                    throw new PolicyException("Record created but could not retrieve saved data.");

                _logger.LogInformation(
                    "EmployeeWorkType created successfully. ID {Id}, EmployeeId {EmployeeId}, WorkTypeId {WorkTypeId}",
                    created.EmployeeWorkTypeId,
                    request.EmployeeId,
                    request.WorkTypeId
                );

                return MapToResponse(savedEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create EmployeeWorkType for EmployeeId {EmployeeId}", request.EmployeeId);
                throw new PolicyException("Failed to create Employee Work Type.", ex);
            }
        }

        // ===============================================
        // 🔹 UPDATE
        // ===============================================
        public async Task<EmployeeWorkTypeResponse> UpdateAsync(EmployeeWorkTypeUpdateRequest request)
        {
            if (request == null || request.EmployeeWorkTypeId <= 0)
                throw new PolicyException("Invalid update request.");

            ValidateUpdateRequest(request);

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var existing = await _repository.GetByIdAsync(request.EmployeeWorkTypeId, companyId);

                if (existing == null || existing.CompanyId != companyId)
                    throw new PolicyException("Work type record not found or not accessible.");

                // Update all fields, including new ones
                existing.EmployeeId = request.EmployeeId;
                existing.WorkTypeId = request.WorkTypeId;
                existing.CategoryId = request.CategoryId;
                existing.WorkNatureId = request.WorkNatureId;
                existing.EmploymentTypeId = request.EmploymentTypeId;
                existing.EffectiveFrom = request.EffectiveFrom;
                existing.EffectiveTo = request.EffectiveTo;
                existing.IsActive = request.IsActive;
                existing.UpdatedBy = userId;
                existing.UpdatedAt = DateTime.UtcNow;

                var updatedEntity = await _repository.UpdateAsync(existing);

                if (updatedEntity == null)
                    throw new PolicyException("Update failed. No changes were saved.");

                // Use updatedEntity for response
                var refreshed = updatedEntity;
                _logger.LogInformation("EmployeeWorkType updated successfully. ID {Id}", updatedEntity.EmployeeWorkTypeId);

                return MapToResponse(refreshed);
                // Fetch the updated record again
               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update EmployeeWorkType ID {Id}", request.EmployeeWorkTypeId);
                throw new PolicyException("Failed to update Employee Work Type.", ex);
            }
        }
        // ===============================================
        // 🔹 GET ALL
        // ===============================================
        public async Task<List<EmployeeWorkTypeResponse>> GetAllAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var result = await _repository.GetAllAsync(companyId);

                return result.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch employee work types");
                throw new PolicyException("Something went wrong while retrieving work types.", ex);
            }
        }

        // ===============================================
        // 🔹 GET BY ID
        // ===============================================
        public async Task<EmployeeWorkTypeResponse> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new PolicyException("Invalid ID.");

            try
            {
                int companyId = GetCurrentCompanyId();

                var record = await _repository.GetByIdAsync(id , companyId);

                if (record == null || record.CompanyId != companyId)
                    throw new PolicyException("Work type record not found.");

                return MapToResponse(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch EmployeeWorkType ID {Id}", id);
                throw new PolicyException("Failed to retrieve employee work type.", ex);
            }
        }

        // ===============================================
        // 🔹 DELETE
        // ===============================================
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new PolicyException("Invalid ID.");

            try
            {
                int companyId = GetCurrentCompanyId();

                var record = await _repository.GetByIdAsync(id , companyId);

                if (record == null || record.CompanyId != companyId)
                    throw new PolicyException("Work type record not found.");

                var result = await _repository.DeleteAsync(id);

                _logger.LogInformation("EmployeeWorkType deleted. ID {Id}", id);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete EmployeeWorkType ID {Id}", id);
                throw new PolicyException("Unable to delete work type.", ex);
            }
        }

        // ===============================================
        // 🔧 HELPERS
        // ===============================================
        private EmployeeWorkTypeResponse MapToResponse(EmployeeWorkType model)
        {
            return new EmployeeWorkTypeResponse
            {
                EmployeeWorkTypeId = model.EmployeeWorkTypeId,
                EmployeeId = model.EmployeeId,
                WorkTypeId = model.WorkTypeId,
                CategoryId = model.CategoryId,             // added
                WorkNatureId = model.WorkNatureId,         // added
                EmploymentTypeId = model.EmploymentTypeId, // added
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                CompanyId = model.CompanyId,
                IsActive = model.IsActive,
                CreatedBy = model.CreatedBy ?? 0,          // safe default
                CreatedOn = model.CreatedAt,
                UpdatedBy = model.UpdatedBy,
                UpdatedOn = model.UpdatedAt
            };
        }


        public async Task<string> ImportEmployeeWorkTypesAsync(Stream fileStream)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                _logger.LogInformation("Starting EmployeeWorkType import for CompanyId: {CompanyId}", companyId);

                // 1️⃣ Read Excel rows
                var importedRows = ExcelHelper.ImportFromExcel<EmployeeWorkTypeImportDto1>(fileStream);

                if (!importedRows.Any())
                {
                    _logger.LogWarning("Import failed: No rows found in Excel.");
                    return "No data found in the Excel file.";
                }

                // 2️⃣ Load reference masters
                var employees = await _employeeService.GetAllAsync();
                var workTypes = (await _workTypeMasterService.GetAllWorkTypesAsync()).ToList();
                var categories = (await _categoryService.GetAllCategoriesAsync()).ToList();
                var workNatures = (await _workNatureMasterService.GetAllWorkNaturesAsync()).ToList();
                var employmentTypes = (await _employmentTypeMasterService.GetAllEmploymentTypesAsync()).ToList();

                // Convert to dictionaries
                var employeeDict = employees.ToDictionary(e => e.EmployeeCode.Trim().ToLower(), e => e);
                var workTypeDict = workTypes.ToDictionary(w => w.WorkTypeName.Trim().ToLower(), w => w);
                var categoryDict = categories.ToDictionary(c => c.CategoryName.Trim().ToLower(), c => c);
                var workNatureDict = workNatures.ToDictionary(n => n.WorkNatureName.Trim().ToLower(), n => n);
                var employmentTypeDict = employmentTypes.ToDictionary(et => et.EmploymentTypeName.Trim().ToLower(), et => et);

                var errorList = new List<string>();
                int rowNumber = 1;

                foreach (var row in importedRows)
                {
                    rowNumber++;

                    try
                    {
                        if (row == null)
                        {
                            string msg = $"Row {rowNumber}: Empty or invalid row.";
                            errorList.Add(msg);
                            _logger.LogWarning(msg);
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(row.EmployeeCode) ||
                            string.IsNullOrWhiteSpace(row.WorkTypeName) ||
                            string.IsNullOrWhiteSpace(row.CategoryName) ||
                            string.IsNullOrWhiteSpace(row.WorkNatureName) ||
                            string.IsNullOrWhiteSpace(row.EmploymentTypeName))
                        {
                            string msg = $"Row {rowNumber}: Missing required fields.";
                            errorList.Add(msg);
                            _logger.LogWarning(msg);
                            continue;
                        }

                        string empCode = row.EmployeeCode.Trim().ToLower();
                        string workType = row.WorkTypeName.Trim().ToLower();
                        string category = row.CategoryName.Trim().ToLower();
                        string workNature = row.WorkNatureName.Trim().ToLower();
                        string empTypeName = row.EmploymentTypeName.Trim().ToLower();

                        // ===== Employee lookup =====
                        if (!employeeDict.TryGetValue(empCode, out var emp))
                        {
                            string msg = $"Row {rowNumber}: Employee not found - {row.EmployeeCode}";
                            errorList.Add(msg);
                            _logger.LogWarning(msg);
                            continue;
                        }

                        // ===== Category lookup/create =====
                        if (!categoryDict.TryGetValue(category, out var cat))
                        {
                            _logger.LogInformation("Row {RowNumber}: Category not found. Creating '{CategoryName}'", rowNumber, row.CategoryName);

                            cat = await _categoryService.CreateCategoryAsync(new CategoryMasterRequest
                            {
                                CategoryName = row.CategoryName.Trim(),
                                IsActive = true
                            });

                            categoryDict.Add(category, cat);
                        }

                        // ===== Work Nature lookup/create =====
                        if (!workNatureDict.TryGetValue(workNature, out var wn))
                        {
                            _logger.LogInformation("Row {RowNumber}: Work Nature not found. Creating '{WorkNatureName}'", rowNumber, row.WorkNatureName);

                            wn = await _workNatureMasterService.CreateWorkNatureAsync(new WorkNatureMasterRequest
                            {
                                WorkNatureName = row.WorkNatureName.Trim(),
                                IsActive = true
                            });

                            workNatureDict.Add(workNature, wn);
                        }

                        // ===== Employment Type lookup/create =====
                        if (!employmentTypeDict.TryGetValue(empTypeName, out var et))
                        {
                            _logger.LogInformation("Row {RowNumber}: Employment Type not found. Creating '{EmploymentTypeName}'", rowNumber, row.EmploymentTypeName);

                            et = await _employmentTypeMasterService.CreateEmploymentTypeAsync(new EmploymentTypeMasterRequest
                            {
                                EmploymentTypeName = row.EmploymentTypeName.Trim(),
                                IsActive = true
                            });

                            employmentTypeDict.Add(empTypeName, et);
                        }

                        // ===== Work Type lookup/create =====
                        if (!workTypeDict.TryGetValue(workType, out var wt))
                        {
                            _logger.LogInformation("Row {RowNumber}: Work Type not found. Creating '{WorkTypeName}'", rowNumber, row.WorkTypeName);

                            wt = await _workTypeMasterService.CreateWorkTypeAsync(new WorkTypeMasterRequest
                            {
                                WorkTypeName = row.WorkTypeName.Trim(),
                                CategoryId = cat.CategoryId,
                                WorkNatureId = wn.WorkNatureId,
                                EmploymentTypeId = et.EmploymentTypeId,
                                IsActive = true
                            });

                            workTypeDict.Add(workType, wt);
                        }

                        // ===== Check existing =====
                        var existingMapping =
                            await _repository.GetByEmployeeAndWorkTypeAsync(emp.Id, wt.WorkTypeId, companyId);

                        if (existingMapping != null)
                        {
                            bool needsUpdate =
                                existingMapping.CategoryId != cat.CategoryId ||
                                existingMapping.WorkNatureId != wn.WorkNatureId ||
                                existingMapping.EmploymentTypeId != et.EmploymentTypeId;

                            if (needsUpdate)
                            {
                                existingMapping.CategoryId = cat.CategoryId;
                                existingMapping.WorkNatureId = wn.WorkNatureId;
                                existingMapping.EmploymentTypeId = et.EmploymentTypeId;
                                existingMapping.UpdatedAt = DateTime.UtcNow;
                                existingMapping.UpdatedBy = userId;

                                await _repository.UpdateAsync(existingMapping);

                                _logger.LogInformation("Row {RowNumber}: Updated existing mapping for Employee {EmployeeCode} and WorkType {WorkTypeName}", rowNumber, row.EmployeeCode, row.WorkTypeName);
                            }
                            else
                            {
                                _logger.LogInformation("Row {RowNumber}: Mapping exists for Employee {EmployeeCode} and WorkType {WorkTypeName}, skipping", rowNumber, row.EmployeeCode, row.WorkTypeName);
                            }

                            continue;
                        }

                        // ===== Create new mapping =====
                        var model = new EmployeeWorkType
                        {
                            EmployeeId = emp.Id,
                            WorkTypeId = wt.WorkTypeId,
                            CategoryId = cat.CategoryId,
                            WorkNatureId = wn.WorkNatureId,
                            EmploymentTypeId = et.EmploymentTypeId,
                            IsActive = true,
                            EffectiveFrom = DateTime.UtcNow,
                            CompanyId = companyId,
                            CreatedBy = userId,
                            CreatedAt = DateTime.UtcNow
                        };

                        await _repository.CreateAsync(model);

                        _logger.LogInformation("Row {RowNumber}: Successfully imported Employee {EmployeeCode}", rowNumber, row.EmployeeCode);
                    }
                    catch (Exception ex)
                    {
                        string err = $"Row {rowNumber}: Unexpected error - {ex.Message}";
                        errorList.Add(err);

                        _logger.LogError(ex, "Error processing row {RowNumber}", rowNumber);
                    }
                }

                if (errorList.Any())
                {
                    _logger.LogWarning("Import completed with errors. Total Error Count: {Count}", errorList.Count);
                    return "Import completed with some issues:\n" + string.Join("\n", errorList);
                }

                _logger.LogInformation("Employee WorkType import completed successfully.");
                return "Employee WorkType imported successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error during WorkType import.");
                return $"Import failed due to an unexpected error: {ex.Message}";
            }
        }



        public class ExportResult
        {
            public byte[] FileContent { get; set; }
            public List<string> Messages { get; set; } = new List<string>();
        }

        public async Task<ExportResult> ExportEmployeeWorkTypesAsync()
        {
            var result = new ExportResult();

            try
            {
                int companyId = GetCurrentCompanyId();

                // 1️⃣ Fetch all employees
                var employees = await _employeeService.GetAllAsync();
                var empDict = employees.ToDictionary(e => e.Id, e => e);

                // 2️⃣ Fetch all master data
                var categories = await _categoryService.GetAllCategoriesAsync();
                var categoryDict = categories.ToDictionary(c => c.CategoryId, c => c.CategoryName);

                var employmentTypes = await _employmentTypeMasterService.GetAllEmploymentTypesAsync();
                var employmentTypeDict = employmentTypes.ToDictionary(e => e.EmploymentTypeId, e => e.EmploymentTypeName);

                var workTypes = await _workTypeMasterService.GetAllWorkTypesAsync();
                var workTypeDict = workTypes.ToDictionary(w => w.WorkTypeId, w => w);

                var workNatures = await _workNatureMasterService.GetAllWorkNaturesAsync();
                var workNatureDict = workNatures.ToDictionary(n => n.WorkNatureId, n => n.WorkNatureName);

                // 3️⃣ Fetch employee work type records
                var records = await _repository.GetAllAsync(companyId);

                // 4️⃣ Prepare export DTO list
                var exportList = new List<EmployeeWorkTypeExportDto>();

                foreach (var r in records)
                {
                    empDict.TryGetValue(r.EmployeeId, out var emp);
                    workTypeDict.TryGetValue(r.WorkTypeId, out var wt);

                    if (emp == null)
                        result.Messages.Add($"⚠ Employee with ID {r.EmployeeId} not found.");
                    if (wt == null)
                        result.Messages.Add($"⚠ WorkType with ID {r.WorkTypeId} not found.");

                    exportList.Add(new EmployeeWorkTypeExportDto
                    {
                        EmployeeCode = emp?.EmployeeCode ?? "N/A",
                        EmployeeName = emp?.FullName ?? "N/A",
                        WorkTypeName = wt?.WorkTypeName ?? "N/A",
                        CategoryName = wt != null
                            ? categoryDict.GetValueOrDefault(wt.CategoryId, "N/A")
                            : "N/A",
                        EmploymentTypeName = wt != null
                            ? employmentTypeDict.GetValueOrDefault(wt.EmploymentTypeId, "N/A")
                            : "N/A",
                        WorkNatureName = wt != null
                            ? workNatureDict.GetValueOrDefault(wt.WorkNatureId, "N/A")
                            : "N/A",
                    });
                }

                result.FileContent = ExcelHelper.ExportToExcel(exportList, "EmployeeWorkTypes");
                result.Messages.Add($"✅ Export completed successfully with {exportList.Count} records.");

                return result;
            }
            catch (Exception ex)
            {
                result.Messages.Add($"❌ Export failed: {ex.Message}");
                return result;
            }
        }
        private void ValidateCreateRequest(EmployeeWorkTypeRequest request)
        {
            var errors = new List<string>();

            if (request.EmployeeId <= 0) errors.Add("Invalid Employee ID.");
            if (request.WorkTypeId <= 0) errors.Add("Invalid Work Type ID.");

            if (errors.Any())
                throw new PolicyException(string.Join(" | ", errors));
        }

        private void ValidateUpdateRequest(EmployeeWorkTypeUpdateRequest request)
        {
            var errors = new List<string>();

            if (request.EmployeeWorkTypeId <= 0) errors.Add("Invalid Work Type record ID.");
            if (request.EmployeeId <= 0) errors.Add("Invalid Employee ID.");
            if (request.WorkTypeId <= 0) errors.Add("Invalid Work Type ID.");

            if (errors.Any())
                throw new PolicyException(string.Join(" | ", errors));
        }

        private int GetCurrentUserId() =>
            int.Parse(_httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new PolicyException("User context missing."));

        private int GetCurrentCompanyId() =>
            _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
            ?? throw new PolicyException("Company context missing.");
    }
}
