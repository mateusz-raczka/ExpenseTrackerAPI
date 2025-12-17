using AutoMapper;
using ExpenseTracker.Core.Models;
using LoginRequest = ExpenseTracker.DTO.Request.LoginRequest;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class LoginMapperProfiles : Profile
    {
        public LoginMapperProfiles()
        {
            CreateMap<Login, LoginRequest>().ReverseMap();
        }
    }
}
