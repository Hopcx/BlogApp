using BlogApp.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
        

namespace BlogApp.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;
        private readonly string _baseUrl;

        private static readonly string[] AllowedTypes =
            ["image/jpeg", "image/png", "image/webp", "image/gif"];
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        public LocalFileStorageService(IConfiguration config)
        {
            _baseUrl = config.GetValue<string>("AppSettings:BaseUrl")
                ?? "https://localhost:7001";

            // Lấy đường dẫn từ config hoặc dùng thư mục hiện tại
            var basePath = config.GetValue<string>("AppSettings:UploadPath")
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            _uploadPath = Path.Combine(basePath, "uploads");

            // Tạo thư mục nếu chưa có
            Directory.CreateDirectory(_uploadPath);
            Directory.CreateDirectory(Path.Combine(_uploadPath, "posts"));
            Directory.CreateDirectory(Path.Combine(_uploadPath, "avatars"));
        }

        public async Task<string> UploadAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            CancellationToken ct = default)
        {
            // Validate type
            if (!AllowedTypes.Contains(contentType.ToLower()))
                throw new InvalidOperationException(
                    "Chỉ chấp nhận file ảnh (JPG, PNG, WEBP, GIF)");

            // Validate size
            if (fileStream.Length > MaxFileSize)
                throw new InvalidOperationException(
                    "File quá lớn. Tối đa 5MB");

            // Tạo tên file unique
            var ext = Path.GetExtension(fileName).ToLower();
            var uniqueName = $"{Guid.NewGuid():N}{ext}";

            // Xác định subfolder
            var subfolder = contentType.Contains("avatar") ? "avatars" : "posts";
            var filePath = Path.Combine(_uploadPath, subfolder, uniqueName);

            // Lưu file
            await using var fs = File.Create(filePath);
            fileStream.Seek(0, SeekOrigin.Begin);
            await fileStream.CopyToAsync(fs, ct);

            // Trả về URL
            return $"{_baseUrl}/uploads/{subfolder}/{uniqueName}";
        }

        public Task DeleteAsync(string fileUrl, CancellationToken ct = default)
        {
            try
            {
                var uri = new Uri(fileUrl);
                var relativePath = uri.AbsolutePath.TrimStart('/');
                var fullPath = Path.Combine(
                    _uploadPath,
                    "..",
                    relativePath.Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch
            {
                // Ignore
            }

            return Task.CompletedTask;
        }
    }
}
