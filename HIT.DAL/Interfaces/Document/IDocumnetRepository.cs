using HIT.DAL.Models.Company;
using HIT.DAL.Models.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Document
{
    public interface IDocumnetRepository
    {
        Task<int> UploadDocumentAsync(DocumnetModel documnetModel);
        Task<IEnumerable<DocumnetModel>> GetAllUploadDocumentAsync(int compnayId);
        Task<DocumnetModel?> GetUploadDocumentByIdAsync(int id , int compnayId);
        Task<IEnumerable<DocumnetModel>> GetUploadedDocumentsByEmployeeId(int employeeId, int companyId);
            }
}
