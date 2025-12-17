using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class CurrencyTypeMapperProfiles : Profile
    {
        public CurrencyTypeMapperProfiles() 
        {
            CreateMap<CurrencyType, CurrencyTypeResponse>().ReverseMap();
        }
    }
}
