using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IImportExportService<T>
    {
        Task<byte[]> ExportAsync(); // Export all from repo
        Task<byte[]> ExportAsync(IEnumerable<T> list); // Export a specific list
        Task<List<T>> ImportAsync(Stream fileStream);
    }

}
