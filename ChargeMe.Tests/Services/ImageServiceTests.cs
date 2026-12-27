using BLL.Services;
using Microsoft.AspNetCore.Http;

namespace ChargeMe.Tests.Services;

public class ImageServiceTests : IDisposable
{
    private readonly string _folderPath;
    private readonly ImageService _imageService;

    public ImageServiceTests()
    {
        _folderPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_folderPath);
        _imageService = new ImageService(_folderPath);
    }

    [Fact]
    public async Task SaveAsync_SavesValidImageAndReturnsFileName()
    {
        await using var content = new MemoryStream(new byte[] { 1, 2, 3 });
        var file = new FormFile(content, 0, content.Length, "ImageFile", "photo.PNG");

        var fileName = await _imageService.SaveAsync(file);

        var savedFilePath = Path.Combine(_folderPath, fileName);
        Assert.True(File.Exists(savedFilePath));
        Assert.Equal(new byte[] { 1, 2, 3 }, await File.ReadAllBytesAsync(savedFilePath));
    }

    [Fact]
    public async Task SaveAsync_UsesNewGuidFileName()
    {
        await using var content = new MemoryStream(new byte[] { 1 });
        var file = new FormFile(content, 0, content.Length, "ImageFile", "photo.jpg");

        var fileName = await _imageService.SaveAsync(file);

        Assert.NotEqual("photo.jpg", fileName);
        Assert.Equal(".jpg", Path.GetExtension(fileName));
        Assert.True(Guid.TryParse(Path.GetFileNameWithoutExtension(fileName), out _));
    }

    [Fact]
    public async Task SaveAsync_ThrowsForDisallowedExtension()
    {
        await using var content = new MemoryStream(new byte[] { 1 });
        var file = new FormFile(content, 0, content.Length, "ImageFile", "photo.gif");

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _imageService.SaveAsync(file));

        Assert.Contains("Only .jpg, .jpeg, .png, and .webp", exception.Message);
    }

    [Fact]
    public async Task SaveAsync_ThrowsForFileOver5Mb()
    {
        await using var content = new MemoryStream(new byte[5 * 1024 * 1024 + 1]);
        var file = new FormFile(content, 0, content.Length, "ImageFile", "photo.jpg");

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _imageService.SaveAsync(file));

        Assert.Contains("must not exceed 5 MB", exception.Message);
    }

    [Fact]
    public void Delete_RemovesExistingFile()
    {
        var fileName = "existing.jpg";
        var filePath = Path.Combine(_folderPath, fileName);
        File.WriteAllBytes(filePath, new byte[] { 1 });

        _imageService.Delete(fileName);

        Assert.False(File.Exists(filePath));
    }

    [Fact]
    public void Delete_DoesNotThrowForMissingFile()
    {
        var exception = Record.Exception(() => _imageService.Delete("missing.jpg"));

        Assert.Null(exception);
    }

    public void Dispose()
    {
        if (Directory.Exists(_folderPath))
            Directory.Delete(_folderPath, recursive: true);
    }
}
