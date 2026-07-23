using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;
using ProductManagementAPI.Repositories.Interfaces;

namespace ProductManagementAPI.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task AddBrandsAsync(List<Brand> brands)
        {
            await _context.Brands.AddRangeAsync(brands);
        }

        public async Task<List<Product>> GetProductsBySellerAsync(
            int sellerId,
            int pageNumber,
            int pageSize)
        {
            return await _context.Products
                .Where(x => x.SellerId == sellerId)
                .Include(x => x.Brands)
                .OrderByDescending(x => x.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetProductCountAsync(int sellerId)
        {
            return await _context.Products
                .Where(x => x.SellerId == sellerId)
                .CountAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Products
                .Include(x => x.Brands)
                .FirstOrDefaultAsync(x => x.Id == productId);
        }

        public Task DeleteProductAsync(Product product)
        {
            _context.Products.Remove(product);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}