using AutoMapper;
using ExpenseTracker.Core.Models;
using ExpenseTracker.DTO.Request;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class TokenMapperProfiles : Profile
    {
        public TokenMapperProfiles() 
        {
            CreateMap<JwtToken, JwtTokenResponse>().ReverseMap();
            CreateMap<RefreshToken, RefreshTokenResponse>().ReverseMap();
            CreateMap<RefreshToken, RefreshTokenRequest>().ReverseMap();
        }
    }
}
