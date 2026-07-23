using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagementAPI.Models
{
    public class Seller
    {
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [MaxLength(15)]
        public string MobileNo { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        public User User { get; set; }

        public ICollection<SellerSkill> SellerSkills { get; set; }
            = new List<SellerSkill>();

        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}