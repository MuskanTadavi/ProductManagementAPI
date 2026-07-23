using System.ComponentModel.DataAnnotations;

namespace ProductManagementAPI.Models
{
    public class User
    {
        
        
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string PasswordHash { get; set; } = string.Empty;

            [Required]
            public string Role { get; set; } = string.Empty; // Admin / Seller

            public Seller? Seller { get; set; }
        }
}


