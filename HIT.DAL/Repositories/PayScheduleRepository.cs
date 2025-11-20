using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.DbRaw;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories
{
    // Make it implement both the generic repository and specific repo
    public class PayScheduleRepository : IPayScheduleRepository, IRepository<PaySchedule>
    {
        private readonly IDbConnection _db;

        public PayScheduleRepository(IDbConnection db)
        {
            _db = db;
        }

        // Generic IRepository methods
        public async Task<PaySchedule?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM PaySchedules WHERE Id = @Id";
            var result = await _db.QueryFirstOrDefaultAsync<PayScheduleDbRaw>(sql, new { Id = id });

            if (result == null) return null;

            return MapDbRawToPaySchedule(result);
        }

        public async Task<List<PaySchedule>> GetAllAsync()
        {
            var sql = "SELECT * FROM PaySchedules";
            var rawList = await _db.QueryAsync<PayScheduleDbRaw>(sql);
            return rawList.Select(MapDbRawToPaySchedule).ToList();
        }

        public async Task<int> CreateAsync(PaySchedule ps)
        {
            // Print object before saving
            Console.WriteLine("▶ Creating PaySchedule:");
            foreach (var prop in ps.GetType().GetProperties())
            {
                var value = prop.GetValue(ps);
                if (value is IEnumerable<string> list && !(value is string))
                    Console.WriteLine($"  {prop.Name}: '{string.Join(", ", list)}'");
                else
                    Console.WriteLine($"  {prop.Name}: '{value}'");
            }

            var sql = @"
INSERT INTO PaySchedules
(Name, WorkWeekDays, SalaryBasedOn, OrganizationWorkingDays, PayOnType, SpecificPayDay, FirstPayrollStartFrom, PayFrequency, CompanyId, CreatedBy, CreatedOn)
VALUES
(@Name, @WorkWeekDays, @SalaryBasedOn, @OrganizationWorkingDays, @PayOnType, @SpecificPayDay, @FirstPayrollStartFrom, @PayFrequency, @CompanyId, @CreatedBy, @CreatedOn);
SELECT CAST(SCOPE_IDENTITY() as int)";

            var param = new
            {
                ps.Name,
                WorkWeekDays = string.Join(",", ps.WorkWeekDays ?? new List<string>()),
                ps.SalaryBasedOn,
                ps.OrganizationWorkingDays,
                ps.PayOnType,
                ps.SpecificPayDay,
                ps.FirstPayrollStartFrom,
                ps.PayFrequency,
                ps.CompanyId,
                ps.CreatedBy,
                ps.CreatedOn
            };

            // Print SQL and parameters
            Console.WriteLine("▶ SQL Parameters:");
            foreach (var p in param.GetType().GetProperties())
            {
                Console.WriteLine($"  {p.Name}: {p.GetValue(param)}");
            }

            var id = await _db.ExecuteScalarAsync<int>(sql, param);
            Console.WriteLine($"✅ Inserted PaySchedule ID: {id}");
            return id;
        }


        public async Task<bool> UpdateAsync(PaySchedule ps)
        {
            var sql = @"
        UPDATE PaySchedules SET
            Name = @Name,
            WorkWeekDays = @WorkWeekDays,
            SalaryBasedOn = @SalaryBasedOn,
            OrganizationWorkingDays = @OrganizationWorkingDays,
            PayOnType = @PayOnType,
            SpecificPayDay = @SpecificPayDay,
            FirstPayrollStartFrom = @FirstPayrollStartFrom,
            PayFrequency = @PayFrequency,
            UpdatedBy = @UpdatedBy,
            UpdatedOn = @UpdatedOn
        WHERE Id = @Id AND CompanyId = @CompanyId";

            var param = new
            {
                ps.Id,
                ps.Name,
                WorkWeekDays = string.Join(",", ps.WorkWeekDays ?? new List<string>()),
                ps.SalaryBasedOn,
                ps.OrganizationWorkingDays,
                ps.PayOnType,
                ps.SpecificPayDay,
                ps.FirstPayrollStartFrom,
                ps.PayFrequency,
                ps.UpdatedBy,
                UpdatedOn = ps.UpdatedOn ?? DateTime.UtcNow,
                ps.CompanyId
            };

            var rows = await _db.ExecuteAsync(sql, param);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id, int companyId)
        {
            var sql = "DELETE FROM PaySchedules WHERE Id = @Id AND CompanyId = @CompanyId";
            var rows = await _db.ExecuteAsync(sql, new { Id = id, CompanyId = companyId });
            return rows > 0;
        }

        // Specific repository method
        public async Task<List<PaySchedule>> GetAllAsync(int companyId)
        {
            var sql = "SELECT * FROM PaySchedules WHERE CompanyId = @CompanyId";
            var rawList = await _db.QueryAsync<PayScheduleDbRaw>(sql, new { CompanyId = companyId });
            return rawList.Select(MapDbRawToPaySchedule).ToList();
        }

        // Mapping helper
        private PaySchedule MapDbRawToPaySchedule(PayScheduleDbRaw r)
        {
            return new PaySchedule
            {
                Id = r.Id,
                Name = r.Name,
                WorkWeekDays = r.WorkWeekDays?.Split(',').ToList() ?? new List<string>(),
                SalaryBasedOn = r.SalaryBasedOn,
                OrganizationWorkingDays = r.OrganizationWorkingDays,
                PayOnType = r.PayOnType,
                SpecificPayDay = r.SpecificPayDay,
                FirstPayrollStartFrom = r.FirstPayrollStartFrom,
                PayFrequency = r.PayFrequency,
                CompanyId = r.CompanyId,
                CreatedBy = r.CreatedBy,
                CreatedOn = r.CreatedOn,
                UpdatedBy = r.UpdatedBy,
                UpdatedOn = r.UpdatedOn
            };
        }
        public async Task<PaySchedule?> GetByNameAsync(string name, int companyId)
        {
            var sql = "SELECT * FROM PaySchedules WHERE Name = @Name AND CompanyId = @CompanyId";
            var result = await _db.QueryFirstOrDefaultAsync<PayScheduleDbRaw>(sql, new { Name = name, CompanyId = companyId });
            return result == null ? null : MapDbRawToPaySchedule(result);
        }
        public async Task<PaySchedule?> GetByCompanyIdAsync( int companyId)
        {
            var sql = "SELECT * FROM PaySchedules WHERE  CompanyId = @CompanyId";
            var result = await _db.QueryFirstOrDefaultAsync<PayScheduleDbRaw>(sql, new {CompanyId = companyId });
            return result == null ? null : MapDbRawToPaySchedule(result);
        }
    }
}
