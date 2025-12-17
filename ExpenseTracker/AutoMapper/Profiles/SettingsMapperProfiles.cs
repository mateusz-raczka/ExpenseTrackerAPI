using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class SettingsMapperProfiles : Profile
    {
        public SettingsMapperProfiles()
        {
            CreateMap<Settings, SettingsResponse>().ReverseMap();
            CreateMap<SettingsRequest, Settings>().ReverseMap();
        }
    }
}
