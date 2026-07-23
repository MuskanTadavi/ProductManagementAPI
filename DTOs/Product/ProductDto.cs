using System.ComponentModel.DataAnnotations;

namespace ProductManagementAPI.DTOs.Product
{
    public class ProductDto
    {
        [Required]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public string ProductDescription { get; set; } = string.Empty;

        [Required]
        public List<BrandDto> Brands { get; set; } = new();
    }
}