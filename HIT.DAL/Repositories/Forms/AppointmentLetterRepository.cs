using Dapper;
using HIT.DAL.db;
using HIT.DAL.Models.Forms;
using HIT.DAL.Interfaces.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class AppointmentLetterRepository : BaseRepository, IAppointmentLetterRepository
    {
        // Fetch AppointmentLetter by id (basic)
        public async Task<AppointmentLetter> GetAppointmentLetterByIdAsync(int appointmentId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM AppointmentLetter 
                    WHERE AppointmentId = @AppointmentId AND CompanyId = @CompanyId;
                ";

                var appointmentLetter = await connection.QueryFirstOrDefaultAsync<AppointmentLetter>(sql, new { AppointmentId = appointmentId, CompanyId = companyId });

                if (appointmentLetter != null)
                {
                    // Fetch Salary Components
                    string salarySql = @"
                        SELECT * FROM SalaryComponent 
                        WHERE AppointmentId = @AppointmentId;
                    ";
                    var salaryComponents = await connection.QueryAsync<SalaryComponent>(salarySql, new { AppointmentId = appointmentId });
                    appointmentLetter.SalaryComponents = salaryComponents.AsList();
                }

                return appointmentLetter;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAppointmentLetterByIdAsync failed: " + ex.Message);
                throw;
            }
        }

        // Fetch all AppointmentLetters for a company
        public async Task<List<AppointmentLetter>> GetAllAppointmentLettersAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM AppointmentLetter WHERE CompanyId = @CompanyId;
                ";
                var result = await connection.QueryAsync<AppointmentLetter>(sql, new { CompanyId = companyId });

                var appointmentLetters = result.AsList();

                // Optionally fetch salary components for each appointment letter
                foreach (var letter in appointmentLetters)
                {
                    string salarySql = @"
                        SELECT * FROM SalaryComponent 
                        WHERE AppointmentId = @AppointmentId;
                    ";
                    var salaryComponents = await connection.QueryAsync<SalaryComponent>(salarySql, new { AppointmentId = letter.AppointmentId });
                    letter.SalaryComponents = salaryComponents.AsList();
                }

                return appointmentLetters;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllAppointmentLettersAsync failed: " + ex.Message);
                throw;
            }
        }

        // Create Appointment Letter and related Salary Components
        public async Task<int> CreateAppointmentLetterAsync(AppointmentLetter appointmentLetter)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var parameters = new DynamicParameters();

                parameters.Add("EmployeeName", appointmentLetter.EmployeeName, DbType.String);
                parameters.Add("FatherName", appointmentLetter.FatherName, DbType.String);
                parameters.Add("DesignationId", appointmentLetter.DesignationId, DbType.Int32);
                parameters.Add("DepartmentId", appointmentLetter.DepartmentId, DbType.Int32);
                parameters.Add("DateOfJoining", appointmentLetter.DateOfJoining, DbType.DateTime);
                parameters.Add("IssueDate", appointmentLetter.IssueDate, DbType.DateTime);
                parameters.Add("TermsAndConditions", appointmentLetter.TermsAndConditions, DbType.String);
                parameters.Add("AuthorizedPersonName", appointmentLetter.AuthorizedPersonName, DbType.String);
                parameters.Add("AuthorizedDesignation", appointmentLetter.AuthorizedDesignation, DbType.String);
                parameters.Add("DigitalSignatureUrl", appointmentLetter.DigitalSignatureUrl, DbType.String);
                parameters.Add("CompanyLogoUrl", appointmentLetter.CompanyLogoUrl, DbType.String);
                parameters.Add("CompanyId", appointmentLetter.CompanyId, DbType.Int32);
                parameters.Add("Email", appointmentLetter.Email, DbType.String);
                parameters.Add("CreatedBy", appointmentLetter.CreatedBy, DbType.Int32);
                parameters.Add("CreatedOn", appointmentLetter.CreatedOn, DbType.DateTime);

                // New fields:
                parameters.Add("OrganizationName", appointmentLetter.OrganizationName, DbType.String);
                parameters.Add("OrganizationAddress", appointmentLetter.OrganizationAddress, DbType.String);

                string sql = @"
          INSERT INTO AppointmentLetter
(
    EmployeeName,
    FatherName,
    DesignationId,
    DepartmentId,
    DateOfJoining,
    IssueDate,
    TermsAndConditions,
    AuthorizedPersonName,
    AuthorizedDesignation,
    DigitalSignatureUrl,
    CompanyLogoUrl,
    CompanyId,
    Email,
    CreatedBy,
    CreatedOn,
    OrganizationName,
    OrganizationAddress
)
VALUES
(
    @EmployeeName,
    @FatherName,
    @DesignationId,
    @DepartmentId,
    @DateOfJoining,
    @IssueDate,
    @TermsAndConditions,
    @AuthorizedPersonName,
    @AuthorizedDesignation,
    @DigitalSignatureUrl,
    @CompanyLogoUrl,
    @CompanyId,
    @Email,
    @CreatedBy,
    @CreatedOn,
    @OrganizationName,
    @OrganizationAddress
);
            SELECT CAST(SCOPE_IDENTITY() as int);
        ";

                int appointmentId = await connection.QuerySingleAsync<int>(sql, parameters, transaction);

                if (appointmentLetter.SalaryComponents != null)
                {
                    string salaryInsertSql = @"
                INSERT INTO SalaryComponent 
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

                    foreach (var component in appointmentLetter.SalaryComponents)
                    {
                        var salaryParams = new DynamicParameters();
                        salaryParams.Add("AppointmentId", appointmentId, DbType.Int32);
                        salaryParams.Add("ComponentName", component.ComponentName, DbType.String);
                        salaryParams.Add("Amount", component.Amount, DbType.String);

                        await connection.ExecuteAsync(salaryInsertSql, salaryParams, transaction);
                    }
                }

                await transaction.CommitAsync();
                return appointmentId;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateAppointmentLetterAsync failed: " + ex.Message);
                throw;
            }
        }

    }
}
