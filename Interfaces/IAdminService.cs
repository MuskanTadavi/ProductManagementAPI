using ProductManagementAPI.DTOs.Common;
using ProductManagementAPI.DTOs.Seller;

namespace ProductManagementAPI.Interfaces
{
    public interface IAdminService
    {
        Task<ResponseDto> CreateSellerAsync(CreateSellerDto dto);

        Task<ResponseDto> GetSellersAsync(int pageNumber, int pageSize);

        

      
    }
}