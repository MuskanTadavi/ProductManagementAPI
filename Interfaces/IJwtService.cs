using ProductManagementAPI.Models;

namespace ProductManagementAPI.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}