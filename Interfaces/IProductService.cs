using ProductManagementAPI.DTOs.Common;
using ProductManagementAPI.DTOs.Product;

public interface IProductService
{
    Task<ResponseDto> AddProductAsync(ProductDto dto, int sellerId);

    Task<ResponseDto> GetProductsAsync(int sellerId, int pageNumber, int pageSize);

    Task<byte[]> GenerateProductPdfAsync(int productId, int sellerId);

    Task<ResponseDto> DeleteProductAsync(int productId, int sellerId);
}