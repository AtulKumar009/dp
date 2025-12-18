using Dapper;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Models;
using HIT.DAL.Models.Company;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Company
{
    public class OrganizationProfileRepository : IOrganizationProfileRepository
    {
        private readonly IDbConnection _db;

        public OrganizationProfileRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(OrganizationProfile profile)
        {
            var sql = @"
INSERT INTO dbo.OrganizationProfile
(CompanyId, CompanyAddressId, OrgLogo, OrgHeaderImage, OrgFooterImage,
 OrgSignature, BusinessCountry, Industry, CompanyEmail, CreatedAt)
VALUES
(@CompanyId, @CompanyAddressId, @OrgLogo, @OrgHeaderImage, @OrgFooterImage,
 @OrgSignature, @BusinessCountry, @Industry, @CompanyEmail, GETUTCDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await _db.ExecuteScalarAsync<int>(sql, profile);
        }

        public async Task<bool> UpdateFullAsync(OrganizationProfile profile)
        {
            var sql = @"
UPDATE dbo.OrganizationProfile SET
    CompanyAddressId = @CompanyAddressId,
    OrgLogo = @OrgLogo,
    OrgHeaderImage = @OrgHeaderImage,
    OrgFooterImage = @OrgFooterImage,
    OrgSignature = @OrgSignature,
    BusinessCountry = @BusinessCountry,
    Industry = @Industry,
    CompanyEmail = @CompanyEmail
WHERE OrganizationProfileId = @OrganizationProfileId AND CompanyId = @CompanyId";

            return await _db.ExecuteAsync(sql, profile) > 0;
        }

        public async Task<bool> UpdatePartialAsync(int id, int companyId, Dictionary<string, object> fields)
        {
            if (!fields.Any()) return false;

            var setParts = fields.Select(x => $"{x.Key} = @{x.Key}");
            var sql = $@"
UPDATE dbo.OrganizationProfile
SET {string.Join(",", setParts)}
WHERE OrganizationProfileId = @Id AND CompanyId = @CompanyId";

            fields.Add("Id", id);
            fields.Add("CompanyId", companyId);

            return await _db.ExecuteAsync(sql, fields) > 0;
        }

        public async Task<OrganizationProfile?> GetByCompanyIdAsync(int companyId)
        {
            var sql = @"
SELECT op.*,
       cm.CompanyId, cm.CompanyName, cm.CompanyCode, cm.CreatedBy, cm.CreatedAt,
       wl.Id, wl.Name, wl.AddressLine1, wl.AddressLine2, wl.City, wl.State, wl.PinCode, wl.CompanyId AS WLCompanyId
FROM OrganizationProfile op
JOIN CompanyMasters cm ON op.CompanyId = cm.CompanyId
JOIN WorkLocations wl ON op.CompanyAddressId = wl.Id
WHERE op.CompanyId = @CompanyId";

            return (await _db.QueryAsync<OrganizationProfile, CompanyMaster, WorkLocation, OrganizationProfile>(
                sql,
                (op, cm, wl) =>
                {
                    op.Company = cm;
                    op.WorkLocation = wl;
                    return op;
                },
                new { CompanyId = companyId },
                splitOn: "CompanyId,Id"
            )).FirstOrDefault();
        }

        public async Task<WorkLocation?> GetWorkLocationByIdAsync(int id)
        {
            var sql = @"SELECT * FROM WorkLocations WHERE Id = @Id";
            return (await _db.QueryAsync<WorkLocation>(sql, new { Id = id })).FirstOrDefault();
        }
        public async Task<IEnumerable<OrganizationProfile>> GetAllAsync()
        {
            var sql = @"
SELECT op.*,
       cm.CompanyId, cm.CompanyName, cm.CompanyCode, cm.CreatedBy, cm.CreatedAt,
       wl.Id, wl.Name, wl.AddressLine1, wl.AddressLine2, wl.City, wl.State, wl.PinCode, wl.CompanyId AS WLCompanyId
FROM OrganizationProfile op
JOIN CompanyMasters cm ON op.CompanyId = cm.CompanyId
JOIN WorkLocations wl ON op.CompanyAddressId = wl.Id";

            return await _db.QueryAsync<OrganizationProfile, CompanyMaster, WorkLocation, OrganizationProfile>(
                sql,
                (op, cm, wl) =>
                {
                    op.Company = cm;
                    op.WorkLocation = wl;
                    return op;
                },
                splitOn: "CompanyId,Id"
            );
        }
    }
}
