using ProductManagementAPI.Models;

namespace ProductManagementAPI.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task AddUserAsync(User user);

        Task AddSellerAsync(Seller seller);

        Task AddSellerSkillsAsync(List<SellerSkill> sellerSkills);

        Task<List<Seller>> GetSellersAsync(int pageNumber, int pageSize);

        Task<int> GetSellerCountAsync();

        Task SaveChangesAsync();
    }
}