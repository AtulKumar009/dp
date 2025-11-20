using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.BankDetailss;
using HIT.Common.DTOs.BankDetailss;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.BankDetailss;
using HIT.DAL.Models.Bank_Details;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.BankDetailss
{
    public class BankDetailService :IBankDetailService
    {

        private readonly IBankDetailsRepository _bankDetailsRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IEmployeeService _employeeService;

        public  BankDetailService(
            IBankDetailsRepository bankDetailsRepository,
            IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper, IEmployeeService employeeService)
        {
            _bankDetailsRepository = bankDetailsRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _employeeService = employeeService;
        }


        public async Task<BankDetailsResponse> CreateBankDetails(BankDetailsRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                if (string.IsNullOrEmpty(request.BankName) || string.IsNullOrEmpty(request.AccountNumber) || string.IsNullOrEmpty(request.IFSCCode) || string.IsNullOrEmpty(request.BranchName))
                {
                    throw new ArgumentException("Bank details fields cannot be empty");
                }
                var model = new BankDetails
                {
                    BankName = request.BankName,
                    AccountNumber = request.AccountNumber,
                    IFSCCode = request.IFSCCode,
                    AccountType = request.AccountType,
                    BranchName = request.BranchName,
                    BranchAddress = request.BranchAddress,
                    AccountHolderName = request.AccountHolderName,
                    PaymentMode = request.PaymentMode,
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId

                };
                int BankDetailsId = await _bankDetailsRepository.CreateBankDetailsAsync(model);
                return new BankDetailsResponse
                {
                    BankDetailId = BankDetailsId,
                    BankName = request.BankName,
                    AccountNumber = request.AccountNumber,
                    AccountType= request.AccountType,
                    IFSCCode = request.IFSCCode,
                    BranchName = request.BranchName,
                    BranchAddress = request.BranchAddress,
                    AccountHolderName = request.AccountHolderName,
                    PaymentMode = request.PaymentMode,
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId


                };
            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }


        public async Task<IEnumerable<BankDetailsResponse>> GetAllBankDetailsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // Fetch companyId from token
                var BankDetails = await _bankDetailsRepository.GetAllBankDetailssAsync(companyId);

                return BankDetails.Select(x => new BankDetailsResponse
                {
                    BankDetailId = x.BankDetailId,
                    BankName = x.BankName,
                    AccountNumber = x.AccountNumber,
                    AccountType = x.AccountType,
                   
                    IFSCCode = x.IFSCCode,
                    BranchName = x.BranchName,
                    BranchAddress = x.BranchAddress,
                    AccountHolderName = x.AccountHolderName,
                    PaymentMode = x.PaymentMode,
                    EmployeeId = x.EmployeeId,
                    CompanyId = x.CompanyId
                }).ToList();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                throw;
            }
        }
        public async Task<bool> ImportBankDetailsFromExcelAsync(byte[] fileContent)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                using var stream = new MemoryStream(fileContent);
                var importList = ExcelHelper.ImportFromExcel<BankDetailsExcelDto>(stream);

                var employees = await _employeeService.GetAllAsync();
                var failedRows = new List<string>();

                foreach (var item in importList)
                {
                    var employee = employees.FirstOrDefault(e => e.EmployeeCode == item.EmployeeCode);
                    if (employee == null)
                    {
                        failedRows.Add(item.EmployeeCode);
                        continue;
                    }

                    var model = new BankDetails
                    {
                        EmployeeId = employee.Id,
                        BankName = item.BankName,
                        AccountNumber = item.AccountNumber,
                        IFSCCode = item.IFSCCode,
                        AccountType = item.AccountType,
                        BranchName = item.BranchName,
                        BranchAddress = item.BranchAddress,
                        AccountHolderName = item.AccountHolderName,
                        PaymentMode = item.PaymentMode,
                        CompanyId = companyId
                    };

                    var existing = await _bankDetailsRepository.GetBankDetailsByEmployeeIdAsync(employee.Id, companyId);
                    if (existing.Any())
                        await _bankDetailsRepository.UpdateBankDetailsAsync(model);
                    else
                        await _bankDetailsRepository.CreateBankDetailsAsync(model);
                }

                if (failedRows.Any())
                {
                    var failedStr = string.Join(", ", failedRows);
                    throw new Exception($"The following EmployeeCodes were not found: {failedStr}");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error importing bank details: {ex.Message}");
                throw;
            }
        }

        public async Task<List<BankDetailsResponse>> GetBankDetaislByEmployeeId(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // get company context from token

                // Fetch bank details entities from repository
                var bankDetails = await _bankDetailsRepository.GetBankDetailsByEmployeeIdAsync(employeeId, companyId);

                // Map entities to DTO
                return bankDetails.Select(b => new BankDetailsResponse
                {
                    BankDetailId = b.BankDetailId,
                    BankName = b.BankName,
                    AccountNumber = b.AccountNumber,
                    IFSCCode = b.IFSCCode,
                    AccountType = b.AccountType,
                    BranchName = b.BranchName,
                    BranchAddress = b.BranchAddress,
                    AccountHolderName = b.AccountHolderName,
                    PaymentMode = b.PaymentMode,
                    CompanyId = b.CompanyId,
                    EmployeeId = b.EmployeeId
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching bank details: {ex.Message}");
                throw;
            }
        }
        public async Task<bool> UpdateBankDetails(BankDetailsUpdateRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var model = new BankDetails
                {
                    BankDetailId = request.BankDetailId,
                    BankName = request.BankName,
                    AccountNumber = request.AccountNumber,
                    IFSCCode = request.IFSCCode,
                    AccountType = request.AccountType,
                    BranchName = request.BranchName,
                    BranchAddress = request.BranchAddress,
                    AccountHolderName = request.AccountHolderName,
                    PaymentMode = request.PaymentMode,
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId
                };

                return await _bankDetailsRepository.UpdateBankDetailsAsync(model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating bank details: {ex.Message}");
                throw;
            }
        }
        public async Task<byte[]> ExportBankDetailsToExcelAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var employees = await _employeeService.GetAllAsync(); // ⚠️ inject IEmployeeService
                var bankDetailsList = await _bankDetailsRepository.GetAllBankDetailssAsync(companyId);

                var exportList = bankDetailsList.Select(bd =>
                {
                    var employee = employees.FirstOrDefault(e => e.Id == bd.EmployeeId);

                    return new BankDetailsExcelDto
                    {
                        EmployeeCode = employee?.EmployeeCode ?? "N/A",
                        EmployeeName = employee?.FullName ?? "N/A",
                        BankName = bd.BankName,
                        AccountNumber = bd.AccountNumber,
                        IFSCCode = bd.IFSCCode,
                        AccountType = bd.AccountType,
                        BranchName = bd.BranchName,
                        BranchAddress = bd.BranchAddress,
                        AccountHolderName = bd.AccountHolderName,
                        PaymentMode = bd.PaymentMode
                    };
                }).ToList();

                return ExcelHelper.ExportToExcel(exportList, "EmployeeBankDetails");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error exporting bank details: {ex.Message}");
                throw;
            }
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
    }
}
