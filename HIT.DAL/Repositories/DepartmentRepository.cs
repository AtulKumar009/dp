using HIT.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using HIT.DAL.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace HIT.DAL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly IDbConnection _db;

        public DepartmentRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(Department dept, int companyId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", dept.Name, DbType.String, size: 100);
                parameters.Add("@Description", dept.Description, DbType.String);
                parameters.Add("@AdminUserId", dept.AdminUserId, DbType.Int32);
                parameters.Add("@CompanyId", companyId, DbType.Int32);
                parameters.Add("@NewDepartmentId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await _db.ExecuteAsync("usp_CreateDepartment", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<int>("@NewDepartmentId");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while creating department: {ex.Message}");
                throw new ApplicationException("Database error occurred while creating department", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while creating department: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, Department dept, int companyId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                parameters.Add("@Name", dept.Name, DbType.String, size: 100);
                parameters.Add("@Description", dept.Description, DbType.String);
                parameters.Add("@CompanyId", companyId, DbType.Int32);

                var rowsAffected = await _db.ExecuteAsync("usp_UpdateDepartment", parameters, commandType: CommandType.StoredProcedure);

                if (rowsAffected == 0)
                {
                    Console.WriteLine($"No department found with ID {id} for company {companyId}");
                    return false;
                }

                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while updating department: {ex.Message}");
                throw new ApplicationException("Database error occurred while updating department", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while updating department: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id, int companyId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                parameters.Add("@CompanyId", companyId, DbType.Int32);

                var rowsAffected = await _db.ExecuteAsync("usp_DeleteDepartment", parameters, commandType: CommandType.StoredProcedure);

                if (rowsAffected == 0)
                {
                    Console.WriteLine($"No department found with ID {id} for company {companyId}");
                    return false;
                }

                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while deleting department: {ex.Message}");
                throw new ApplicationException("Database error occurred while deleting department", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while deleting department: {ex.Message}");
                throw;
            }
        }

        public async Task<Department?> GetByIdAsync(int id, int companyId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                parameters.Add("@CompanyId", companyId, DbType.Int32);

                var department = await _db.QueryFirstOrDefaultAsync<Department>(
                    "usp_GetDepartmentById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (department == null)
                {
                    Console.WriteLine($"Department with ID {id} not found for company {companyId}");
                }

                return department;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while fetching department by ID: {ex.Message}");
                throw new ApplicationException("Database error occurred while fetching department", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching department by ID: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Department>> GetAllAsync(int companyId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId, DbType.Int32);

                var result = await _db.QueryAsync<Department>(
                    "usp_GetAllDepartmentsByCompany",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                var departments = result.ToList();
                Console.WriteLine($"Found {departments.Count} departments for company {companyId}");

                return departments;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while fetching all departments: {ex.Message}");
                throw new ApplicationException("Database error occurred while fetching departments", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching all departments: {ex.Message}");
                throw;
            }
        }

        public async Task<int[]> BulkInsertAsync(List<Department> departments, int companyId)
        {
            try
            {
                if (departments == null || !departments.Any())
                {
                    Console.WriteLine("No departments provided for bulk insert");
                    return Array.Empty<int>();
                }

                var table = new DataTable();
                table.Columns.Add("Name", typeof(string));
                table.Columns.Add("Description", typeof(string));
                table.Columns.Add("AdminUserId", typeof(int));
                table.Columns.Add("CompanyId", typeof(int));

                foreach (var dept in departments)
                {
                    table.Rows.Add(
                        dept.Name?.Trim() ?? string.Empty,
                        dept.Description ?? string.Empty,
                        dept.AdminUserId ?? (object)DBNull.Value,
                        companyId
                    );
                }

                var parameters = new DynamicParameters();
                parameters.Add("@Departments", table.AsTableValuedParameter("DepartmentTVP"));

                var insertedIds = (await _db.QueryAsync<int>(
                    "usp_BulkInsertDepartments",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToArray();

                Console.WriteLine($"Bulk insert completed. Inserted {insertedIds.Length} departments for company {companyId}");
                return insertedIds;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error during bulk insert: {ex.Message}");
                throw new ApplicationException("Database error occurred during bulk insert", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during bulk insert: {ex.Message}");
                throw;
            }
        }

        public async Task<Department?> GetByNameAsync(string name, int companyId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Department name cannot be null or empty");
                    return null;
                }

                string query = "SELECT * FROM Departments WHERE Name = @Name AND CompanyId = @CompanyId";

                var department = await _db.QueryFirstOrDefaultAsync<Department>(query, new
                {
                    Name = name.Trim(),
                    CompanyId = companyId
                });

                if (department == null)
                {
                    Console.WriteLine($"Department with name '{name}' not found for company {companyId}");
                }

                return department;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while fetching department by name: {ex.Message}");
                throw new ApplicationException("Database error occurred while fetching department by name", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching department by name: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id, int companyId)
        {
            try
            {
                var department = await GetByIdAsync(id, companyId);
                return department != null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking if department exists: {ex.Message}");
                throw;
            }
        }

        public async Task<int> GetCountAsync(int companyId)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Departments WHERE CompanyId = @CompanyId";
                return await _db.ExecuteScalarAsync<int>(query, new { CompanyId = companyId });
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while getting department count: {ex.Message}");
                throw new ApplicationException("Database error occurred while getting department count", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while getting department count: {ex.Message}");
                throw;
            }
        }
    }
}