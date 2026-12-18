using chatyRealtime.Application.Interfaces.Upload.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace chatyRealtime.Infrastructure.Services.Upload.Services;

public class FileUploadService(IWebHostEnvironment webHostEnvironment) : IFileUploadService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    public string UploadFolder
    {
        get => Path.Combine(webHostEnvironment.WebRootPath ?? Path.Combine(webHostEnvironment.ContentRootPath, "wwwroot"), "uploads");
    }
    public async Task<string> UploadAsync(IFormFile formFile)
    {
        if (formFile is null || formFile.Length == 0)
            throw new ArgumentException("Image is required.");
        
        if (formFile.Length > MaxFileSize)
            throw new ArgumentException("Maximum image size is 5 MB.");

        Directory.CreateDirectory(UploadFolder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(formFile.FileName).ToLowerInvariant()}";
        
        var filePath = Path.Combine(UploadFolder, fileName);

        try
        {
            await using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write);
            
            await formFile.CopyToAsync(stream);
            
            return fileName;
        }
        catch
        {
            if (File.Exists(filePath)) 
                File.Delete(filePath);

            throw;
        }
    }
}
