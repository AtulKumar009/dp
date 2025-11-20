using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.Extensions.Logging;
using System.Data;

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
            (EmployeeCode, FullName, DateOfJoining, WorkEmail, MobileNumber, IsDirector, Gender, DepartmentId, DesignationId, WorkLocationId, PayScheduleId, PortalAccessEnabled, CompanyId,AadhaarCardNumber)
            VALUES 
            (@EmployeeCode, @FullName, @DateOfJoining, @WorkEmail, @MobileNumber, @IsDirector, @Gender, @DepartmentId, @DesignationId, @WorkLocationId, @PayScheduleId, @PortalAccessEnabled, @CompanyId , @AadhaarCardNumber);
            SELECT CAST(SCOPE_IDENTITY() as int);";

                var employeeId = await _conn.ExecuteScalarAsync<int>(query, employee);

                _logger?.LogInformation("Employee created successfully | EmployeeId:{EmployeeId} | FullName:{FullName}", employeeId, employee.FullName);

                return employeeId;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to create employee | EmployeeCode:{EmployeeCode} | FullName:{FullName}", employee.EmployeeCode, employee.FullName);
                throw;
            }
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            string query = "SELECT * FROM Employees WHERE Id = @Id";
            return await _conn.QueryFirstOrDefaultAsync<Employee>(query, new { Id = id });
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            string query = "SELECT * FROM Employees";
            var result = await _conn.QueryAsync<Employee>(query);
            return result.ToList();
        }

        public async Task<bool> UpdateAsync(Employee employee)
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

            return await _conn.ExecuteAsync(query, employee) > 0;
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
