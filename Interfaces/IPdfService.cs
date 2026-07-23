using ProductManagementAPI.Models;

namespace ProductManagementAPI.Interfaces
{
    public interface IPdfService
    {
        byte[] GenerateProductPdf(Product product);
    }
}