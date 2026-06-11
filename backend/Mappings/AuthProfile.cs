using AutoMapper;
using FixIt.Api.DTOs.Auth;
using FixIt.Api.Entities;

namespace FixIt.Api.Mappings;

public class AuthProfile : Profile
{
    public AuthProfile()
    {
        CreateMap<ApplicationUser, UserResponseDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Roles, opt => opt.Ignore());
    }
}
