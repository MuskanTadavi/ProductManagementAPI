using ProductManagementAPI.Models;

namespace ProductManagementAPI.Repositories.Interfaces
{
    public interface ISellerRepository
    {
        Task<Seller?> GetSellerByUserIdAsync(int userId);

        Task SaveChangesAsync();
    }
}