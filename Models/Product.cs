using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagementAPI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [ForeignKey("Seller")]
        public int SellerId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public string ProductDescription { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public Seller Seller { get; set; }

        public ICollection<Brand> Brands { get; set; }
            = new List<Brand>();
    }
}