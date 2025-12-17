using AutoMapper;
using ExpenseTracker.Core.Models;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class AuthMapperProfiles : Profile
    {
        public AuthMapperProfiles()
        {
            CreateMap<Auth, AuthResponse>().ReverseMap();
        }
    }
}
