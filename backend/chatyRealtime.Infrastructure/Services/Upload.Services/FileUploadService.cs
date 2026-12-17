using chatyRealtime.Application.Interfaces.Upload.Interfaces;
using Microsoft.AspNetCore.Http;

namespace chatyRealtime.Infrastructure.Services.Upload.Services;

public class FileUploadService : IFileUploadService
{
    public async Task<string> UploadAsync(IFormFile formFile)
    {
        var uploadFolder = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory())!.ToString(), "chatyRealtime.API", "wwwroot", "uploads");
        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }
        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(formFile.FileName);
        var filePath = Path.Combine(uploadFolder, fileName);
        await using var stream = new FileStream(filePath, FileMode.Create);
        await formFile.CopyToAsync(stream);
        return fileName;
    }
}
