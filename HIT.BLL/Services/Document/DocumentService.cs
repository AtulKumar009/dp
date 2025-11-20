using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Document;
using HIT.Common.DTOs.Document;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Document;
using HIT.DAL.Models.Document;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Document
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumnetRepository _documnetRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<DocumentService> _logger;
        private readonly ICloudinaryService _cloudinaryService;

        public DocumentService(
            IDocumnetRepository documnetRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor,
            IEmployeeService employeeService,
            ILogger<DocumentService> logger,
            ICloudinaryService cloudinaryService)
        {
            _documnetRepository = documnetRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _employeeService = employeeService;
            _logger = logger;
            _cloudinaryService = cloudinaryService;
        }

        // 1. Upload document
        public async Task<DocumentResponse> UploaddocumentAsync(DocumentRequest request, Stream fileStream, string fileName, string contentType)
        {
            try
            {
                string cloudinaryUrl;
                if (contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                {
                    cloudinaryUrl = await _cloudinaryService.UploadImageAsync(fileStream, fileName);
                }
                else
                {
                    cloudinaryUrl = await _cloudinaryService.UploadFileAsync(fileStream, fileName);
                }

                int userId = GetCurrentUserId();
                int companyId = GetCurrentCompanyId();

                var docModel = new DocumnetModel
                {
                    DocumnetModelName = request.DocumnetModelName,
                    DocumentUrl = cloudinaryUrl,
                    Remark = request.Remark,
                    UpdlodedBy = userId,
                    UpdloadeddAt = DateTime.UtcNow,
                    CompanyId = companyId
                };

                int id = await _documnetRepository.UploadDocumentAsync(docModel);

                return new DocumentResponse
                {
                    DocumnetModelId = id,
                    DocumnetModelName = docModel.DocumnetModelName,
                    DocumentUrl = docModel.DocumentUrl,
                    Remark = docModel.Remark,
                    UpdlodedBy = docModel.UpdlodedBy,
                    UpdloadeddAt = docModel.UpdloadeddAt,
                    CompanyId = docModel.CompanyId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in uploading document");
                throw;
            }
        }

        // 2. Get document by ID
        public async Task<DocumentResponse> GetDocumnetByIdAsync(int id)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var doc = await _documnetRepository.GetUploadDocumentByIdAsync(id, companyId);
                if (doc == null) throw new ModuleSoftwareException($"Document {id} not found.");

                return MapToResponse(doc);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDocumnetByIdAsync for id {Id}", id);
                throw;
            }
        }

        // 3. Get all documents for company/user
        public async Task<IEnumerable<DocumentResponse>> GetAllDocumentAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var docs = await _documnetRepository.GetAllUploadDocumentAsync(companyId);

                return docs.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllDocumentAsync");
                throw;
            }
        }

        // 4. Get documents by employee
        public async Task<IEnumerable<DocumentResponse>> GetDocumentByEmployeeIdAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var docs = await _documnetRepository.GetUploadedDocumentsByEmployeeId(employeeId, companyId);

                if (docs == null || !docs.Any())
                    throw new ModuleSoftwareException($"No documents found for employee {employeeId}.");

                return docs.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDocumentByEmployeeIdAsync for employeeId {EmployeeId}", employeeId);
                throw;
            }
        }

        // Helper: map DAL -> DTO
        private DocumentResponse MapToResponse(DocumnetModel docModel)
        {
            return new DocumentResponse
            {
                DocumnetModelId = docModel.DocumnetModelId,
                DocumnetModelName = docModel.DocumnetModelName,
                DocumentUrl = docModel.DocumentUrl,
                Remark = docModel.Remark,
                UpdlodedBy = docModel.UpdlodedBy,
                UpdloadeddAt = docModel.UpdloadeddAt,
                CompanyId = docModel.CompanyId
            };
        }

        private int GetCurrentUserId() =>
            int.Parse(_httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new ModuleSoftwareException("User context missing."));

        private int GetCurrentCompanyId() =>
            _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
                ?? throw new ModuleSoftwareException("Company context missing.");
    }
}
