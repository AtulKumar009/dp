using Dapper;
using HIT.DAL.Interfaces.EmployeeAdditional;
using HIT.DAL.Models.EmployeeEntity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.EmployeeAdditional
{
    public class PersonalDetailsRepository : IPersonalDetailsRepository
    {
        private readonly string _connectionString;

        public PersonalDetailsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<bool> AddAsync(EmployeePersonalDetails model)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"
                INSERT INTO EmployeePersonalDetails
                (EmployeeId, DateOfBirth, FatherName, PAN, DifferentlyAbledType, PersonalEmailAddress, 
                 AddressLine1, AddressLine2, City, State, PINCode, CompanyId)
                VALUES
                (@EmployeeId, @DateOfBirth, @FatherName, @PAN, @DifferentlyAbledType, @PersonalEmailAddress, 
                 @AddressLine1, @AddressLine2, @City, @State, @PINCode, @CompanyId);
            ";

            var rows = await conn.ExecuteAsync(sql, model);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(EmployeePersonalDetails model)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"
                UPDATE EmployeePersonalDetails
                SET DateOfBirth = @DateOfBirth,
                    FatherName = @FatherName,
                    PAN = @PAN,
                    DifferentlyAbledType = @DifferentlyAbledType,
                    PersonalEmailAddress = @PersonalEmailAddress,
                    AddressLine1 = @AddressLine1,
                    AddressLine2 = @AddressLine2,
                    City = @City,
                    State = @State,
                    PINCode = @PINCode
                WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId;
            ";

            var rows = await conn.ExecuteAsync(sql, model);
            return rows > 0;
        }

        public async Task<EmployeePersonalDetails?> GetByEmployeeIdAsync(int employeeId, int companyId)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"
                SELECT EmployeePersonalDetailsId, EmployeeId, DateOfBirth, FatherName, PAN, DifferentlyAbledType,
                       PersonalEmailAddress, AddressLine1, AddressLine2, City, State, PINCode, CompanyId
                FROM EmployeePersonalDetails
                WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId;
            ";

            return await conn.QueryFirstOrDefaultAsync<EmployeePersonalDetails>(
                sql,
                new { EmployeeId = employeeId, CompanyId = companyId }
            );
        }

        public async Task<IEnumerable<EmployeePersonalDetails>> GetAllAsync(int companyId)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"
                SELECT EmployeePersonalDetailsId, EmployeeId, DateOfBirth, FatherName, PAN, DifferentlyAbledType,
                       PersonalEmailAddress, AddressLine1, AddressLine2, City, State, PINCode, CompanyId
                FROM EmployeePersonalDetails
                WHERE CompanyId = @CompanyId;
            ";

            return await conn.QueryAsync<EmployeePersonalDetails>(
                sql,
                new { CompanyId = companyId }
            );
        }
    }
}
