using System.ComponentModel.DataAnnotations;

namespace ProductManagementAPI.DTOs.Seller
{
    public class CreateSellerDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string MobileNo { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        [Required]
        public List<int> SkillIds { get; set; } = new();

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}