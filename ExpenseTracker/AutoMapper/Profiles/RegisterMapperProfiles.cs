using AutoMapper;
using ExpenseTracker.Core.Models;
using ExpenseTracker.DTO.Request;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class RegisterMapperProfiles : Profile
    {
        public RegisterMapperProfiles()
        {
            CreateMap<Register, RegisterRequest>().ReverseMap();
        }
    }
}
