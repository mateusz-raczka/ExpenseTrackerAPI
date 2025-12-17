using AutoMapper;
using ExpenseTracker.Core.Models;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class UserMapperProfiles : Profile
    {
        public UserMapperProfiles() 
        {
            CreateMap<UserData, UserDataResponse>().ReverseMap();
        }
    }
}
