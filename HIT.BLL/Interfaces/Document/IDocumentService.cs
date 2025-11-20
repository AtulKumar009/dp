using HIT.Common.DTOs.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Document
{
    public interface IDocumentService
    {
       
        Task<DocumentResponse> GetDocumnetByIdAsync(int  id);
        Task<IEnumerable<DocumentResponse>> GetAllDocumentAsync();
        Task<IEnumerable<DocumentResponse>> GetDocumentByEmployeeIdAsync(int employeeId);
        Task<DocumentResponse> UploaddocumentAsync(DocumentRequest request, Stream fileStream, string fileName, string contentType);
    }
}
