using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(Stream fileStream, string fileName); // Clean, matches implementation
        Task<bool> DeleteImageAsync(string publicId);
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string folder = "files");
    }
}
