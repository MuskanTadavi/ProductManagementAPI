using ProductManagementAPI.DTOs.Common;

namespace ProductManagementAPI.Interfaces
{
    public interface ISellerService
    {
        Task<ResponseDto> GetSellerProfileAsync(int userId);
    }
}