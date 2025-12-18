using Dapper;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class AppointmentLetterRepository : IAppointmentLetterRepository
    {
        private readonly IDbConnection _db;

        public AppointmentLetterRepository(IDbConnection db)
        {
            _db = db;
        }

        // ✅ CREATE Appointment Letter + Salary Components
        public async Task<AppointmentLetter> AddAsync(
            AppointmentLetter entity,
            IDbTransaction? transaction = null)
        {
            const string appointmentSql = @"
INSERT INTO AppointmentLetter
(
    EmployeeId,
    EmployeeName,
    FatherName,
    Email,
    DesignationId,
    DepartmentId,
    DateOfJoining,
    IssueDate,
    PdfUrl,
    TermsAndConditions,
    AuthorizedPersonName,
    CompanyId,
    CreatedBy,
    CreatedOn
)
VALUES
(
    @EmployeeId,
    @EmployeeName,
    @FatherName,
    @Email,
    @DesignationId,
    @DepartmentId,
    @DateOfJoining,
    @IssueDate,
    @PdfUrl,
    @TermsAndConditions,
    @AuthorizedPersonName,
    @CompanyId,
    @CreatedBy,
    @CreatedOn
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

            entity.AppointmentId = await _db.ExecuteScalarAsync<int>(
                appointmentSql, entity, transaction);

            if (entity.SalaryComponents?.Any() == true)
            {
                const string salarySql = @"
INSERT INTO AppointmentSalaryComponents
(
    AppointmentId,
    ComponentName,
    Amount
)
VALUES
(
    @AppointmentId,
    @ComponentName,
    @Amount
);
";

                foreach (var component in entity.SalaryComponents)
                {
                    component.AppointmentId = entity.AppointmentId; // <--- Important!
                    component.SalaryComponentId = await _db.ExecuteScalarAsync<int>(
                        salarySql,
                        new
                        {
                            AppointmentId = component.AppointmentId,
                            component.ComponentName,
                            component.Amount
                        },
                        transaction
                    );
                }
            }

            return entity;
        }

        // ✅ GET BY ID (with Salary Components)
        public async Task<AppointmentLetter?> GetByIdAsync(int id, int companyId)
        {
            const string appointmentSql = @"
SELECT *
FROM AppointmentLetter
WHERE AppointmentId = @AppointmentId
  AND CompanyId = @CompanyId;
";

            var appointment = await _db.QueryFirstOrDefaultAsync<AppointmentLetter>(
                appointmentSql,
                new { AppointmentId = id, CompanyId = companyId });

            if (appointment == null)
                return null;

            const string salarySql = @"
SELECT *
FROM AppointmentSalaryComponents
WHERE AppointmentId = @AppointmentId;
";

            var salaryComponents = await _db.QueryAsync<SalaryComponent>(
                salarySql,
                new { AppointmentId = appointment.AppointmentId });

            appointment.SalaryComponents = salaryComponents.AsList();
            return appointment;
        }

        // ✅ GET ALL (with Salary Components)
        public async Task<List<AppointmentLetter>> GetAllAsync(int companyId)
        {
            const string appointmentSql = @"
SELECT *
FROM AppointmentLetter
WHERE CompanyId = @CompanyId;
";

            var letters = (await _db.QueryAsync<AppointmentLetter>(
                appointmentSql,
                new { CompanyId = companyId }))
                .AsList();

            if (!letters.Any())
                return letters;

            const string salarySql = @"
SELECT *
FROM AppointmentSalaryComponents
WHERE AppointmentId IN @AppointmentIds;
";

            var salaryComponents = await _db.QueryAsync<SalaryComponent>(
                salarySql,
                new { AppointmentIds = letters.Select(x => x.AppointmentId) });

            // Group salary components by AppointmentId
            var salaryLookup = salaryComponents
                .GroupBy(x => x.AppointmentId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Map to each letter
            foreach (var letter in letters)
            {
                letter.SalaryComponents = salaryLookup.ContainsKey(letter.AppointmentId)
                    ? salaryLookup[letter.AppointmentId]
                    : new List<SalaryComponent>();
            }

            return letters;
        }

        // ✅ DELETE Appointment Letter (CASCADE handles salary)
        public async Task<bool> DeleteAsync(
            int id,
            int companyId,
            IDbTransaction? transaction = null)
        {
            const string sql = @"
DELETE FROM AppointmentLetter
WHERE AppointmentId = @AppointmentId
  AND CompanyId = @CompanyId;
";

            var rows = await _db.ExecuteAsync(
                sql,
                new { AppointmentId = id, CompanyId = companyId },
                transaction);

            return rows > 0;
        }
    }
}
