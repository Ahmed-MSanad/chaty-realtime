using Microsoft.AspNetCore.Http;

namespace chatyRealtime.Application.Interfaces.Upload.Interfaces;

public interface IFileUploadService
{
    Task<string> UploadAsync(IFormFile formFile);
}
