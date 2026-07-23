using AutoMapper;
using ProductManagementAPI.DTOs.Seller;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User - SellerResponseDto
            CreateMap<User, SellerResponseDto>()
                .ForMember(dest => dest.MobileNo,
                    opt => opt.MapFrom(src => src.Seller.MobileNo))
                .ForMember(dest => dest.Country,
                    opt => opt.MapFrom(src => src.Seller.Country))
                .ForMember(dest => dest.State,
                    opt => opt.MapFrom(src => src.Seller.State))
                .ForMember(dest => dest.Skills,
                    opt => opt.MapFrom(src =>
                        src.Seller.SellerSkills
                            .Select(x => x.Skill.SkillName)
                            .ToList()));

            // Seller - SellerResponseDto
            CreateMap<Seller, SellerResponseDto>()
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.Email,
                    opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.MobileNo,
                    opt => opt.MapFrom(src => src.MobileNo))
                .ForMember(dest => dest.Country,
                    opt => opt.MapFrom(src => src.Country))
                .ForMember(dest => dest.State,
                    opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.Skills,
                    opt => opt.MapFrom(src =>
                        src.SellerSkills
                            .Select(x => x.Skill.SkillName)
                            .ToList()));
        }
    }
}