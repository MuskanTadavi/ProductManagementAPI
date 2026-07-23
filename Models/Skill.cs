using System.ComponentModel.DataAnnotations;

namespace ProductManagementAPI.Models
{
    public class Skill
    {
        public int Id { get; set; }

        [Required]
        public string SkillName { get; set; } = string.Empty;

        public ICollection<SellerSkill> SellerSkills { get; set; }
            = new List<SellerSkill>();
    }
}