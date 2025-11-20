using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.NominationDeclarationModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Forms
{
    public class NominationDeclarationRepository : BaseRepository, INominationDeclarationRepository
    {
        public async Task<NominationDeclaration> GetNominationDeclarationById(int declarationId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"SELECT * FROM NominationDeclaration 
                               WHERE DeclarationId = @DeclarationId AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<NominationDeclaration>(
                    sql, new { DeclarationId = declarationId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] NominationDeclarationRepository.GetNominationDeclarationById failed: " + ex.Message);
                throw;
            }
        }

        public async Task<List<NominationDeclaration>> GetAllNominationDeclarations(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"SELECT * FROM NominationDeclaration WHERE CompanyId = @CompanyId";
                var result = await connection.QueryAsync<NominationDeclaration>(sql, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] NominationDeclarationRepository.GetAllNominationDeclarations failed: " + ex.Message);
                throw;
            }
        }

        public async Task<int> CreateNominationDeclarationAsync(NominationDeclaration nominationDeclaration)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", nominationDeclaration.EmployeeId);
                parameters.Add("@FullName", nominationDeclaration.FullName);
                parameters.Add("@Designation", nominationDeclaration.Designation);
                parameters.Add("@Department", nominationDeclaration.Department);
                parameters.Add("@DateOfJoining", nominationDeclaration.DateOfJoining);
                parameters.Add("@NomineeName", nominationDeclaration.NomineeName);
                parameters.Add("@Relationship", nominationDeclaration.Relationship);
                parameters.Add("@NomineeDOB", nominationDeclaration.NomineeDOB);
                parameters.Add("@NomineeAddress", nominationDeclaration.NomineeAddress);
                parameters.Add("@NomineeContact", nominationDeclaration.NomineeContact);
                parameters.Add("@CompanyId", nominationDeclaration.CompanyId);
                parameters.Add("@CompanyName", nominationDeclaration.CompanyName);
                parameters.Add("@BenefitType", nominationDeclaration.BenefitType);
                parameters.Add("@NomineeSharePercentage", nominationDeclaration.NomineeSharePercentage);
                parameters.Add("@DeclarationDate", nominationDeclaration.DeclarationDate);
                parameters.Add("@EmployeeSignature", nominationDeclaration.EmployeeSignature);
                parameters.Add("@CreatedBy", nominationDeclaration.CreatedBy);
                parameters.Add("@CreatedOn", nominationDeclaration.CreatedOn);

                string sql = @"
                    INSERT INTO NominationDeclaration
                    (EmployeeId, FullName, Designation, Department, DateOfJoining,
                     NomineeName, Relationship, NomineeDOB, NomineeAddress, NomineeContact,
                     CompanyId, CompanyName, BenefitType, NomineeSharePercentage,
                     DeclarationDate, EmployeeSignature, CreatedBy, CreatedOn)
                    VALUES
                    (@EmployeeId, @FullName, @Designation, @Department, @DateOfJoining,
                     @NomineeName, @Relationship, @NomineeDOB, @NomineeAddress, @NomineeContact,
                     @CompanyId, @CompanyName, @BenefitType, @NomineeSharePercentage,
                     @DeclarationDate, @EmployeeSignature, @CreatedBy, @CreatedOn);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] NominationDeclarationRepository.CreateNominationDeclarationAsync failed: " + ex.Message);
                throw;
            }
        }
    }
}
