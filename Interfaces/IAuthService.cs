using ProductManagementAPI.DTOs.Auth;
using ProductManagementAPI.DTOs.Common;

namespace ProductManagementAPI.Interfaces
{
    public interface IAuthService
    {
        Task<ResponseDto> LoginAsync(LoginDto loginDto);
        
    }
}