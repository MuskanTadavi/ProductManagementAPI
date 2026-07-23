using ProductManagementAPI.DTOs.Common;
using ProductManagementAPI.Interfaces;
using ProductManagementAPI.Repositories.Interfaces;

namespace ProductManagementAPI.Services
{
    public class SellerService : ISellerService
    {
        private readonly ISellerRepository _sellerRepository;

        public SellerService(ISellerRepository sellerRepository)
        {
            _sellerRepository = sellerRepository;
        }

        public async Task<ResponseDto> GetSellerProfileAsync(int userId)
        {
            var seller = await _sellerRepository.GetSellerByUserIdAsync(userId);

            if (seller == null)
            {
                return new ResponseDto
                {
                    Success = false,
                    Message = "Seller not found."
                };
            }

            var response = new
            {
                SellerId = seller.Id,
                Name = seller.User.Name,
                Email = seller.User.Email,
                MobileNo = seller.MobileNo,
                Country = seller.Country,
                State = seller.State,
                Skills = seller.SellerSkills
                                .Select(x => x.Skill.SkillName)
                                .ToList()
            };

            return new ResponseDto
            {
                Success = true,
                Message = "Seller Profile",
                Data = response
            };
        }
    }
}