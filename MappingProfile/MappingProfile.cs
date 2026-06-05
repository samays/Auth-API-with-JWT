using AutoMapper;
using DotNetKutuphaneler.DTOs;
using DotNetKutuphaneler.Models;

namespace DotNetKutuphaneler.MappingProfile
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDto, AppUser>()
                .ForMember(dest => dest.FirstName,
                           opt => opt.MapFrom(src => src.Firstname));  // ✅ küçük/büyük fark
        }

    }
}
