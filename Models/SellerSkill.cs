namespace ProductManagementAPI.Models
{
    public class SellerSkill
    {
        public int SellerId { get; set; }

        public Seller Seller { get; set; }

        public int SkillId { get; set; }

        public Skill Skill { get; set; }
    }
}