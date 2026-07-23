using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ProductManagementAPI.DTOs.Product
{
    public class BrandDto
    {
        [Required]
        public string BrandName { get; set; } = string.Empty;

        [Required]
        public string Detail { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        [Required]
        public IFormFile Image { get; set; }
    }
}