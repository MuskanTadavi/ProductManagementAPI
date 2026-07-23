using AutoMapper;
using BCrypt.Net;
using ProductManagementAPI.DTOs.Common;
using ProductManagementAPI.DTOs.Seller;
using ProductManagementAPI.Interfaces;
using ProductManagementAPI.Models;
using ProductManagementAPI.Repositories.Interfaces;

namespace ProductManagementAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IAuthRepository _authRepository;
        private readonly IMapper _mapper;

        public AdminService(
            IAdminRepository adminRepository,
            IAuthRepository authRepository,
            IMapper mapper)
        {
            _adminRepository = adminRepository;
            _authRepository = authRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDto> CreateSellerAsync(CreateSellerDto dto)
        {
            // Check Email Exists
            var existingUser = await _authRepository.GetUserByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return new ResponseDto
                {
                    Success = false,
                    Message = "Email already exists."
                };
            }

            // Create User
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Seller"
            };

            await _adminRepository.AddUserAsync(user);
            await _adminRepository.SaveChangesAsync();

            // Create Seller
            var seller = new Seller
            {
                UserId = user.Id,
                MobileNo = dto.MobileNo,
                Country = dto.Country,
                State = dto.State
            };

            await _adminRepository.AddSellerAsync(seller);
            await _adminRepository.SaveChangesAsync();

            // Save Seller Skills
            var sellerSkills = dto.SkillIds
                .Select(skillId => new SellerSkill
                {
                    SellerId = seller.Id,
                    SkillId = skillId
                })
                .ToList();

            await _adminRepository.AddSellerSkillsAsync(sellerSkills);
            await _adminRepository.SaveChangesAsync();

            return new ResponseDto
            {
                Success = true,
                Message = "Seller created successfully."
            };
        }

        public async Task<ResponseDto> GetSellersAsync(int pageNumber, int pageSize)
        {
            var sellers = await _adminRepository.GetSellersAsync(pageNumber, pageSize);

            var totalRecords = await _adminRepository.GetSellerCountAsync();

            var data = sellers.Select(x => new SellerResponseDto
            {
                SellerId = x.Id,
                Name = x.User.Name,
                Email = x.User.Email,
                MobileNo = x.MobileNo,
                Country = x.Country,
                State = x.State,
                Skills = x.SellerSkills
                            .Select(s => s.Skill.SkillName)
                            .ToList()
            }).ToList();

            return new ResponseDto
            {
                Success = true,
                Message = "Seller List",
                Data = new
                {
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Sellers = data
                }
            };
        }
    }
}