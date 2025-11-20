using HIT.DAL.Models.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Company
{
    public interface ICompanyRepository
    {
        Task<int> CreateCompanyAsync(CompanyMaster model);
        Task<IEnumerable<CompanyMaster>> GetAllCompaniesAsync();
        Task<CompanyMaster?> GetCompanyByIdAsync(int id);
    }
}
