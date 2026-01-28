using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting; 
using Microsoft.AspNetCore.Http;   
using System.IO;                   
namespace LiveChat.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string type)
        {
            if (file == null || file.Length == 0) return null;

            // تحديد المجلد بناءً على نوع الملف (Images, Docs, Voice)
            string folderName = type switch
            {
                "Image" => "uploads/images",
                "Voice" => "uploads/voice",
                _ => "uploads/documents"
            };

            string uploadsFolder = Path.Combine(_environment.WebRootPath, folderName);

            // إنشاء المجلد إذا لم يكن موجوداً
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // إنشاء اسم فريد للملف لمنع التكرار
            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // إرجاع المسار النسبي لاستخدامه في الفرونت إند
            return $"/{folderName}/{uniqueFileName}";
        }

        public void DeleteFile(string filePath)
        {
            string fullPath = Path.Combine(_environment.WebRootPath, filePath.TrimStart('/'));
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
    }
}
