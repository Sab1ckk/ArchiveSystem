using SearchSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace SearchSystem.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _rootPath;
        private static readonly string[] AllowedExtensions =
            {
                ".pdf",
                ".doc",
                ".docx",
                ".xls",
                ".xlsx",
                ".ppt",
                ".pptx",
                ".jpg",
                ".jpeg",
                ".png"
            };

        public FileStorageService(IConfiguration path)
        {
            _rootPath = path["Storage:RootPath"]
                ?? throw new InvalidOperationException("Не удалось найти RootPath, возможно он не настроен");
        }

        public async Task<(string filePath, string originalFileName)> SaveAsync(IFormFile file)
        {
            string allowedExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(allowedExtension))
            {
                throw new Exception("Недопустимый тип файла.");
            }

            if (file == null || file.Length == 0) throw new Exception("Файл не выбран.");

            var now = DateTime.Now;

            string folder = Path.Combine(
                _rootPath,
                "uploads",
                now.Year.ToString(),
                now.Month.ToString("00"));

            Directory.CreateDirectory(folder);

            string extension = Path.GetExtension(file.FileName);

            string fileName = $"{Guid.NewGuid()}{extension}";

            string fullPath = Path.Combine(folder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);

            await file.CopyToAsync(stream);

            string relativePath = Path.Combine(
                "uploads",
                now.Year.ToString(),
                now.Month.ToString("00"),
                fileName);

            return (relativePath.Replace("\\", "/"), file.FileName);
        }

        public Task DeleteAsync(string? filePath)
        {
            if(string.IsNullOrWhiteSpace(filePath))
            {
                return Task.CompletedTask;
            }

            string fullPath = Path.Combine(_rootPath, filePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }

        public Task<FileStream> OpenReadAsync(string filePath)
        {
            string fullPath = Path.Combine(_rootPath, filePath);

            if (!File.Exists(fullPath)) throw new FileNotFoundException();
            
            FileStream fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            return Task.FromResult(fileStream);
        }
    }
}
