using HIT.BLL.Interfaces.Document;
using HIT.Common.DTOs.Document;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HIT.API.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly ILogger<DocumentController> _logger;

        public DocumentController(IDocumentService documentService, ILogger<DocumentController> logger)
        {
            _documentService = documentService;
            _logger = logger;
        }

        // Upload document endpoint (multipart/form-data)
        [HttpPost("upload")]
        public async Task<IActionResult> UploadDocument([FromForm] DocumentRequest request)
        {
            try
            {
                var file = request.File;
                if (file == null || file.Length == 0)
                    return BadRequest(new { StatusCode = 400, Message = "No file provided." });

                using (var stream = file.OpenReadStream())
                {
                    var response = await _documentService.UploaddocumentAsync(
                        request,
                        stream,
                        file.FileName,
                        file.ContentType
                    );
                    return Ok(new
                    {
                        StatusCode = 200,
                        Message = "Document uploaded successfully.",
                        Data = response
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading document.");
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Error uploading document.",
                    Error = ex.Message
                });
            }
        }
        // Get document by Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            try
            {
                var response = await _documentService.GetDocumnetByIdAsync(id);
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Document retrieved.",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving document by Id {Id}", id);
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Error retrieving document.",
                    Error = ex.Message
                });
            }
        }

        // Get all documents
        [HttpGet]
        public async Task<IActionResult> GetAllDocuments()
        {
            try
            {
                var response = await _documentService.GetAllDocumentAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Documents retrieved.",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all documents.");
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Error retrieving documents.",
                    Error = ex.Message
                });
            }
        }

        // Get document by EmployeeId
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetDocumentByEmployeeId(int employeeId)
        {
            try
            {
                var response = await _documentService.GetDocumentByEmployeeIdAsync(employeeId);
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Document retrieved for employee.",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving documents for employeeId {EmployeeId}", employeeId);
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Error retrieving employee's documents.",
                    Error = ex.Message
                });
            }
        }
    }
}
