using Microsoft.AspNetCore.Http;

namespace ProductManagementAPI.Interfaces
{
    public interface IFileService
    {
        Task<string> UploadImageAsync(IFormFile file);
    }
}