using HIT.Common.DTOs.Company;
using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Company
{
    public interface ICompanyService
    {
        Task<(CompanyMasterResponse company, string newToken)> CreateCompanyAsync(CompanyMasterRequest model, User currentUser);
        Task<IEnumerable<CompanyMasterResponse>> GetAllCompaniesAsync();
        Task<CompanyMasterResponse?> GetCompanyByIdAsync(int id);

    }
}
