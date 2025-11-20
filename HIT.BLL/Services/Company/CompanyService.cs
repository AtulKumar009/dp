using HIT.BLL.Interfaces.Company;
using HIT.Common.DTOs.Company;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Company
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repository;
        private readonly ITokenHelper _tokenHelper;

        public CompanyService(ICompanyRepository repository, ITokenHelper tokenHelper)
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
        }

        public async Task<(CompanyMasterResponse company, string newToken)> CreateCompanyAsync(CompanyMasterRequest model, User currentUser)
        {
            try
            {
                if (model == null)
                    throw new ArgumentNullException(nameof(model));

                var companyModel = new DAL.Models.Company.CompanyMaster
                {
                    CompanyName = model.CompanyName,
                    CompanyCode = model.CompanyCode,
                    CreatedBy = currentUser.Name,
                    CreatedAt = DateTime.UtcNow
                };

                var newCompanyId = await _repository.CreateCompanyAsync(companyModel);

                // Update the user's CompanyId in the JWT
                currentUser.CompanyId = newCompanyId; // refresh user's company
                var newToken = _tokenHelper.GenerateJwt(currentUser);

                var response = new CompanyMasterResponse
                {
                    CompanyId = newCompanyId,
                    CompanyName = companyModel.CompanyName,
                    CompanyCode = companyModel.CompanyCode,
                    CreatedBy = companyModel.CreatedBy,
                    CreatedAt = companyModel.CreatedAt,
                    
                };

                return (response, newToken);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the company.", ex);
            }
        }

        public async Task<IEnumerable<CompanyMasterResponse>> GetAllCompaniesAsync()
        {
            try
            {
                var companies = await _repository.GetAllCompaniesAsync();
                return companies.Select(c => new CompanyMasterResponse
                {
                    CompanyId = c.CompanyId, // FIXED
                    CompanyName = c.CompanyName,
                    CompanyCode = c.CompanyCode,
                    CreatedAt = c.CreatedAt,
                    CreatedBy = c.CreatedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving companies.", ex);
            }
        }

        public async Task<CompanyMasterResponse?> GetCompanyByIdAsync(int id)
        {
            try
            {
                var company = await _repository.GetCompanyByIdAsync(id);
                if (company == null) return null;

                return new CompanyMasterResponse
                {
                    CompanyId = company.CompanyId,
                    CompanyName = company.CompanyName,
                    CompanyCode = company.CompanyCode,
                    CreatedAt = company.CreatedAt,
                    CreatedBy = company.CreatedBy
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the company with ID {id}.", ex);
            }
        }
    }
}
