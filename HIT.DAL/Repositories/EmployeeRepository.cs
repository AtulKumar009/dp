using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace HIT.DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDbConnection _conn;
        private readonly ILogger<EmployeeRepository>? _logger;

        public EmployeeRepository(IDbConnection conn,ILogger<EmployeeRepository> logger)
        {
            _conn = conn;
            _logger = logger;
        }
        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            try
            {
                return await operation(connection);
            }
            finally
            {
                // auto-dispose
            }
        }
        public async Task<int> CreateAsync(Employee employee)
        {
            if (employee == null)
            {
                _logger?.LogWarning("Attempted to create a null Employee object");
                throw new ArgumentNullException(nameof(employee));
            }

            try
            {
                string query = @"
            INSERT INTO Employees 
            (EmployeeCode, FullName, DateOfJoining, WorkEmail, MobileNumber, IsDirector, Gender, 
             DepartmentId, DesignationId, WorkLocationId, PayScheduleId, PortalAccessEnabled, CompanyId, AadhaarCardNumber)
            VALUES 
            (@EmployeeCode, @FullName, @DateOfJoining, @WorkEmail, @MobileNumber, @IsDirector, @Gender, 
             @DepartmentId, @DesignationId, @WorkLocationId, @PayScheduleId, @PortalAccessEnabled, @CompanyId, @AadhaarCardNumber);

            SELECT CAST(SCOPE_IDENTITY() as int);";

                int employeeId = await _conn.ExecuteScalarAsync<int>(query, employee);

                _logger?.LogInformation(
                    "Employee created successfully | EmployeeId={EmployeeId} | FullName={FullName}",
                    employeeId, employee.FullName
                );

                return employeeId;
            }
            catch (SqlException sqlEx)
            {
                _logger?.LogError(sqlEx,
                    "SQL error while creating employee | EmployeeCode={EmployeeCode} | FullName={FullName}",
                    employee.EmployeeCode, employee.FullName
                );
                throw; // SQL issues should propagate
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex,
                    "Unexpected error while creating employee | EmployeeCode={EmployeeCode} | FullName={FullName}",
                    employee.EmployeeCode, employee.FullName
                );

                throw new Exception("Failed to create employee. Check logs for detailed error.");
            }
        }
        public async Task<bool> UpdateEmployeeImageAsync(
    int employeeImageId,
    string imageUrl,
    int updatedBy)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    try
                    {
                        const string sql = @"
                    UPDATE EmployeeImage
                    SET ImageUrl = @ImageUrl,
                        UpdatedAt = GETUTCDATE(),
                        UpdatedBy = @UpdatedBy
                    WHERE EmployeeImageId = @EmployeeImageId";

                        int rows = await conn.ExecuteAsync(sql, new
                        {
                            EmployeeImageId = employeeImageId,
                            ImageUrl = imageUrl,
                            UpdatedBy = updatedBy
                        });

                        if (rows == 0)
                        {
                            _logger.LogWarning(
                                "No employee image found to update | ImageId={ImageId}",
                                employeeImageId);
                        }

                        return rows > 0;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "SQL execution failed while updating employee image | ImageId={ImageId}",
                            employeeImageId);

                        throw; // preserve stack trace
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Repository error in UpdateEmployeeImageAsync | ImageId={ImageId}",
                    employeeImageId);

                throw new Exception(
                    "Failed to update employee image. Please check logs for more details.");
            }
        }
        public async Task<int> CreateProfileImageforEmployee(EmployeeImage employeeImage)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    // 1️⃣ Validate employee
                    var employee = await conn.QueryFirstOrDefaultAsync<Employee>(
                        "SELECT Id FROM Employee WHERE Id = @Id",
                        new { Id = employeeImage.EmployeeId });

                    if (employee == null)
                        throw new InvalidOperationException(
                            $"Employee with Id {employeeImage.EmployeeId} does not exist.");

                    using var transaction = conn.BeginTransaction();

                    try
                    {
                        // 2️⃣ Deactivate old profile image
                        if (employeeImage.ImageCategory == "Profile")
                        {
                            const string deactivateSql = @"
                        UPDATE EmployeeImage
                        SET IsActive = 0,
                            UpdatedAt = GETUTCDATE()
                        WHERE EmployeeId = @EmployeeId
                          AND CompanyId = @CompanyId
                          AND ImageCategory = 'Profile'
                          AND IsActive = 1";

                            await conn.ExecuteAsync(
                                deactivateSql,
                                new { employeeImage.EmployeeId, employeeImage.CompanyId },
                                transaction);
                        }

                        // 3️⃣ Insert new image
                        const string insertSql = @"
                    INSERT INTO EmployeeImage
                    (
                        EmployeeId,
                        CompanyId,
                        ImageUrl,
                        ImageCategory,
                        IsActive,
                        CreatedAt,
                        CreatedBy
                    )
                    VALUES
                    (
                        @EmployeeId,
                        @CompanyId,
                        @ImageUrl,
                        @ImageCategory,
                        1,
                        GETUTCDATE(),
                        @CreatedBy
                    );
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int newId = await conn.ExecuteScalarAsync<int>(
                            insertSql,
                            employeeImage,
                            transaction);

                        transaction.Commit();
                        return newId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "EmployeeRepository.CreateProfileImageforEmployee FAILED | EmployeeId={EmployeeId}",
                    employeeImage.EmployeeId);

                throw new Exception(
                    "Failed to create employee profile image. Please check logs for details.");
            }
        }
        public async Task<EmployeeImage?> GetActiveEmployeeImageAsync(
       int employeeId,
       string imageCategory)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    try
                    {
                        const string sql = @"
                    SELECT TOP 1 *
                    FROM EmployeeImage
                    WHERE EmployeeId = @EmployeeId
                      AND ImageCategory = @ImageCategory
                      AND IsActive = 1
                    ORDER BY CreatedAt DESC";

                        return await conn.QueryFirstOrDefaultAsync<EmployeeImage>(
                            sql,
                            new { EmployeeId = employeeId, ImageCategory = imageCategory });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "SQL execution failed while fetching active employee image | EmployeeId={EmployeeId}, Category={Category}",
                            employeeId, imageCategory);

                        throw; // preserve stack trace
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Repository error in GetActiveEmployeeImageAsync | EmployeeId={EmployeeId}, Category={Category}",
                    employeeId, imageCategory);

                throw new Exception(
                    "Failed to fetch active employee image. Please check logs for more details.");
            }
        }
        public async Task<List<EmployeeImage>> GetEmployeeImagesAsync(int employeeId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    try
                    {
                        const string sql = @"
                    SELECT *
                    FROM EmployeeImage
                    WHERE EmployeeId = @EmployeeId
                    ORDER BY CreatedAt DESC";

                        var result = await conn.QueryAsync<EmployeeImage>(
                            sql,
                            new { EmployeeId = employeeId });

                        return result.ToList();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "SQL execution failed while fetching employee images | EmployeeId={EmployeeId}",
                            employeeId);

                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Repository error in GetEmployeeImagesAsync | EmployeeId={EmployeeId}",
                    employeeId);

                throw new Exception(
                    "Failed to fetch employee images. Please check logs for more details.");
            }
        }

        public async Task<bool> DeactivateEmployeeImageAsync(
      int employeeImageId,
      int updatedBy)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    try
                    {
                        const string sql = @"
                    UPDATE EmployeeImage
                    SET IsActive = 0,
                        UpdatedAt = GETUTCDATE(),
                        UpdatedBy = @UpdatedBy
                    WHERE EmployeeImageId = @EmployeeImageId
                      AND IsActive = 1";

                        int rows = await conn.ExecuteAsync(sql, new
                        {
                            EmployeeImageId = employeeImageId,
                            UpdatedBy = updatedBy
                        });

                        if (rows == 0)
                        {
                            _logger.LogWarning(
                                "No active employee image found to deactivate | ImageId={ImageId}",
                                employeeImageId);
                        }

                        return rows > 0;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "SQL execution failed while deactivating employee image | ImageId={ImageId}",
                            employeeImageId);

                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Repository error in DeactivateEmployeeImageAsync | ImageId={ImageId}",
                    employeeImageId);

                throw new Exception(
                    "Failed to deactivate employee image. Please check logs for more details.");
            }
        }

        public async Task<List<EmployeeImage>> GetActiveEmployeeImagesByEmployeeIdsAsync(
    IEnumerable<int> employeeIds,
    string imageCategory)
        {
            try
            {
                if (employeeIds == null || !employeeIds.Any())
                {
                    _logger.LogWarning(
                        "GetActiveEmployeeImagesByEmployeeIdsAsync called with empty employeeIds.");
                    return new List<EmployeeImage>();
                }

                return await WithConnectionAsync(async conn =>
                {
                    try
                    {
                        const string sql = @"
                    SELECT *
                    FROM EmployeeImage
                    WHERE EmployeeId IN @EmployeeIds
                      AND ImageCategory = @ImageCategory
                      AND IsActive = 1";

                        var result = await conn.QueryAsync<EmployeeImage>(
                            sql,
                            new
                            {
                                EmployeeIds = employeeIds.ToArray(),
                                ImageCategory = imageCategory
                            });

                        return result.ToList();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "SQL execution failed in GetActiveEmployeeImagesByEmployeeIdsAsync. " +
                            "ImageCategory={ImageCategory}",
                            imageCategory);

                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Repository error in GetActiveEmployeeImagesByEmployeeIdsAsync. " +
                    "ImageCategory={ImageCategory}",
                    imageCategory);

                throw new Exception(
                    "Failed to fetch active employee images. Please check logs for more details.");
            }
        }
        public async Task<Employee?> GetByIdAsync(int id)
        {
            try
            {
                string query = "SELECT * FROM Employees WHERE Id = @Id";

                _logger?.LogInformation("Fetching employee | EmployeeId={Id}", id);

                var employee = await _conn.QueryFirstOrDefaultAsync<Employee>(query, new { Id = id });

                if (employee == null)
                {
                    _logger?.LogWarning("No employee found with Id={Id}", id);
                }
                else
                {
                    _logger?.LogInformation("Employee fetched successfully | EmployeeId={Id} | FullName={FullName}",
                        employee.Id, employee.FullName);
                }

                return employee;
            }
            catch (SqlException sqlEx)
            {
                _logger?.LogError(sqlEx, "SQL error while fetching employee | EmployeeId={Id}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error while fetching employee | EmployeeId={Id}", id);
                throw new Exception("Failed to fetch employee. Check logs for more details.");
            }
        }
        public async Task<List<Employee>> GetAllByCompanyAsync(int companyId)
        {
            try
            {
                string query = "SELECT * FROM Employees WHERE CompanyId = @CompanyId";

                var result = await _conn.QueryAsync<Employee>(query, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("EmployeeRepository.GetAllByCompanyAsync FAILED: " + ex.Message);
                throw;
            }
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            string query = "SELECT * FROM Employees";
            var result = await _conn.QueryAsync<Employee>(query);
            return result.ToList();
        }

        public async Task<bool> UpdateAsync(Employee employee)
        {
            try
            {
                string query = @"
            UPDATE Employees SET 
                EmployeeCode = @EmployeeCode,
                FullName = @FullName,
                DateOfJoining = @DateOfJoining,
                WorkEmail = @WorkEmail,
                MobileNumber = @MobileNumber,
                IsDirector = @IsDirector,
                Gender = @Gender,
                DepartmentId = @DepartmentId,
                DesignationId = @DesignationId,
                WorkLocationId = @WorkLocationId,
                AadhaarCardNumber = @AadhaarCardNumber,
                PayScheduleId = @PayScheduleId,
                PortalAccessEnabled = @PortalAccessEnabled,
                CompanyId = @CompanyId
            WHERE Id = @Id";

                int rows = await _conn.ExecuteAsync(query, employee);

                return rows > 0;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL error while updating Employee with Id={Id}", employee.Id);
                throw;  // bubble it up — let upper layers decide
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in UpdateAsync for Employee Id={Id}", employee.Id);
                throw new Exception("Something went wrong while updating employee details. Check logs for more info.");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string query = "DELETE FROM Employees WHERE Id = @Id";
            return await _conn.ExecuteAsync(query, new { Id = id }) > 0;
        }
        public async Task<IEnumerable<Employee>> GetAllByCompanyIdAsync(int companyId)
        {
            const string query = "SELECT * FROM Employees WHERE CompanyId = @CompanyId";
           
            return await _conn.QueryAsync<Employee>(query, new { CompanyId = companyId });
        }

        // NEW: For login verification
        public async Task<EmployeeLogin?> GetByEmailAsync(string email)
        {
            const string query = @"
        SELECT el.Id, el.EmployeeId, el.FullName, el.Email, el.PasswordHash, 
               el.IsActive, e.CompanyId, el.CreatedAt
        FROM EmployeeLogin el
        INNER JOIN Employees e ON el.EmployeeId = e.Id
        WHERE el.Email = @Email AND el.IsActive = 1";

            return await _conn.QueryFirstOrDefaultAsync<EmployeeLogin>(query, new { Email = email });
        }
        public async Task<Employee> GetByIdAsync(int id, int companyId)
        {
            const string query = @"
SELECT 
    Id,
    EmployeeCode,
    FullName,
    DateOfJoining,
    WorkEmail,
    MobileNumber,
    IsDirector,
    Gender,
    DepartmentId,
    DesignationId,
    WorkLocationId,
    PayScheduleId,
   PortalAccessEnabled,
    CompanyId,
AadhaarCardNumber,
    Latitude,
    Longitude
FROM Employees
WHERE Id = @Id AND CompanyId = @CompanyId";

            try
            {
                var employee = await _conn.QueryFirstOrDefaultAsync<Employee>(query, new { Id = id, CompanyId = companyId });
                if (employee == null)
                {
                    _logger.LogWarning("Employee not found | Id:{Id} CompanyId:{CompanyId}", id, companyId);
                    throw new KeyNotFoundException($"Employee {id} not found for Company {companyId}");
                }
                return employee;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee | Id:{Id} CompanyId:{CompanyId}", id, companyId);
                throw;
            }
        }

        public async Task<EmployeeBasic> GetEmployeeBasicAsync(int id, int companyId)
        {
            const string query = @"
        SELECT Id, FullName, DepartmentId, WorkLocationId
        FROM Employees
        WHERE Id = @Id AND CompanyId = @CompanyId";

            var employee = await _conn.QueryFirstOrDefaultAsync<EmployeeBasic>(query, new { Id = id, CompanyId = companyId });

            if (employee == null)
            {
                _logger.LogWarning("Employee not found | Id:{Id} CompanyId:{CompanyId}", id, companyId);
                throw new KeyNotFoundException($"Employee {id} not found for Company {companyId}");
            }

            return employee;
        }
        public async Task<Employee> GetEmployeeByIdAsync(int id, int companyId)
        {
            try
            {
                const string query = @"
            SELECT *
            FROM Employees
            WHERE Id = @Id AND CompanyId = @CompanyId";

                var employee = await _conn.QueryFirstOrDefaultAsync<Employee>(query, new { Id = id, CompanyId = companyId });
                if (employee == null)
                {
                    _logger.LogWarning("Employee not found | Id:{Id} CompanyId:{CompanyId}", id, companyId);
                    throw new Exception($"Employee {id} not found for Company {companyId}");
                }
                return employee;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee | Id:{Id} CompanyId:{CompanyId}", id, companyId);
                throw;
            }
        }


        public async Task<List<Employee>> GetAllEmployeeByCompanyIdAsync(int companyId)
        {
            try
            {
                const string query = @"
            SELECT *
            FROM Employees
            WHERE CompanyId = @CompanyId";

                var result = await _conn.QueryAsync<Employee>(query, new { CompanyId = companyId });

                if (!result.Any())
                {
                    _logger?.LogWarning("No employees found for CompanyId:{CompanyId}", companyId);
                }

                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to fetch employees for CompanyId:{CompanyId}", companyId);
                throw; // rethrow so higher layers can handle it
            }
        }

        public async Task<List<Employee>> GetEmployeesByIdsAsync(IEnumerable<int> ids, int companyId)
        {
            try
            {
                if (ids == null || !ids.Any())
                {
                    _logger?.LogWarning("No employee IDs provided for CompanyId:{CompanyId}", companyId);
                    return new List<Employee>();
                }

                const string query = @"
            SELECT *
            FROM Employees
            WHERE CompanyId = @CompanyId AND Id IN @Ids";

                var result = await _conn.QueryAsync<Employee>(query, new { CompanyId = companyId, Ids = ids });

                if (!result.Any())
                {
                    _logger?.LogWarning("No employees found for provided IDs in CompanyId:{CompanyId}", companyId);
                }

                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to fetch employees by IDs for CompanyId:{CompanyId}", companyId);
                throw; // rethrow to let upper layers handle the exception
            }
        }
        public async Task<Employee?> GetByCodeAsync(string employeeCode, int companyId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(employeeCode))
                {
                    _logger?.LogWarning("Employee code is null or empty for CompanyId:{CompanyId}", companyId);
                    return null;
                }

                const string query = @"
            SELECT *
            FROM Employees
            WHERE EmployeeCode = @EmployeeCode AND CompanyId = @CompanyId";

                var employee = await _conn.QueryFirstOrDefaultAsync<Employee>(query, new { EmployeeCode = employeeCode, CompanyId = companyId });

                if (employee == null)
                {
                    _logger?.LogWarning("No employee found with EmployeeCode:{EmployeeCode} for CompanyId:{CompanyId}", employeeCode, companyId);
                }

                return employee;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to fetch employee by EmployeeCode:{EmployeeCode} for CompanyId:{CompanyId}", employeeCode, companyId);
                throw; // let upper layers handle it
            }
        }
        public async Task<List<Employee>> GetEmployeesByCodesAsync(IEnumerable<string> employeeCodes, int companyId)
        {
            const string query = @"
        SELECT *
        FROM Employees
        WHERE CompanyId = @CompanyId AND EmployeeCode IN @EmployeeCodes";

            var result = await _conn.QueryAsync<Employee>(query, new { CompanyId = companyId, EmployeeCodes = employeeCodes });
            return result.ToList();
        }
    }
}
