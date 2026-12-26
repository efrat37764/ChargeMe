using Microsoft.AspNetCore.Http;

namespace BLL.Services
{
    public class ImageService : IImageService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        private readonly string _folderPath;

        public ImageService(string folderPath)
        {
            _folderPath = folderPath ?? throw new ArgumentNullException(nameof(folderPath));
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            if (file is null || file.Length == 0)
                throw new ArgumentException("An image file is required.", nameof(file));

            if (file.Length > MaxFileSize)
                throw new ArgumentException("The image file must not exceed 5 MB.", nameof(file));

            var extension = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension))
                throw new ArgumentException("Only .jpg, .jpeg, .png, and .webp image files are allowed.", nameof(file));

            var fileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";
            var filePath = Path.Combine(_folderPath, fileName);

            await using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await file.CopyToAsync(stream);

            return fileName;
        }

        public void Delete(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return;

            var safeFileName = Path.GetFileName(fileName);
            if (string.IsNullOrEmpty(safeFileName))
                return;

            var filePath = Path.Combine(_folderPath, safeFileName);
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
