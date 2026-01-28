using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace LiveChat.Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        // تعيد مسار الملف بعد حفظه
        Task<string> UploadFileAsync(IFormFile file, string type);
        void DeleteFile(string filePath);
    }
}
