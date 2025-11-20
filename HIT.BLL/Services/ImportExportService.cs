using HIT.BLL.Interfaces;
using HIT.Common.Helpers;
using HIT.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class ImportExportService<T> : IImportExportService<T> where T : class, new()
    {
        private readonly IRepository<T> _repo;

        public ImportExportService(IRepository<T> repo)
        {
            _repo = repo;
        }

        // ✅ Export all items from repo
        public async Task<byte[]> ExportAsync()
        {
            var data = await _repo.GetAllAsync();
            return ExcelHelper.ExportToExcel(data);
        }

        // ✅ Export a specific list (tenant-aware)
        public async Task<byte[]> ExportAsync(IEnumerable<T> list)
        {
            return await Task.FromResult(ExcelHelper.ExportToExcel(list.ToList()));
        }

        // Import from Excel
        public async Task<List<T>> ImportAsync(Stream fileStream)
        {
            // Skip tenant-specific / protected fields
            var data = ExcelHelper.ImportFromExcel<T>(fileStream, new[] { "CompanyId", "CreatedBy", "UpdatedBy", "CreatedOn" , "UpdatedOn" });
            return await Task.FromResult(data);
        }
    }
}
