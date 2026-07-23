using ProductManagementAPI.Models;

namespace ProductManagementAPI.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task AddProductAsync(Product product);

        Task AddBrandsAsync(List<Brand> brands);
        
        Task<List<Product>> GetProductsBySellerAsync(int sellerId, int pageNumber, int pageSize);

        Task<int> GetProductCountAsync(int sellerId);

        Task<Product?> GetProductByIdAsync(int productId);
        

        Task DeleteProductAsync(Product product);

        Task SaveChangesAsync();
    }
}