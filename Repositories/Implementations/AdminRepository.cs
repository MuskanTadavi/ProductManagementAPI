using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;
using ProductManagementAPI.Repositories.Interfaces;

namespace ProductManagementAPI.Repositories.Implementations
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task AddSellerAsync(Seller seller)
        {
            await _context.Sellers.AddAsync(seller);
        }

        public async Task AddSellerSkillsAsync(List<SellerSkill> sellerSkills)
        {
            await _context.SellerSkills.AddRangeAsync(sellerSkills);
        }

        public async Task<List<Seller>> GetSellersAsync(int pageNumber, int pageSize)
        {
            return await _context.Sellers
                .Include(x => x.User)
                .Include(x => x.SellerSkills)
                    .ThenInclude(x => x.Skill)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetSellerCountAsync()
        {
            return await _context.Sellers.CountAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}