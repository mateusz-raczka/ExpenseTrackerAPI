using AutoMapper;
using ExpenseTracker.Core.Models;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class NbpApiMapperProfiles : Profile
    {
        public NbpApiMapperProfiles() 
        {
            CreateMap<ExchangeRate, ExchangeRateResponse>()
            .ForMember(dest => dest.Rate, opt => opt.MapFrom(src => src.Rates.FirstOrDefault().Mid))
            .ForMember(dest => dest.EffectiveDate, opt => opt.MapFrom(src => src.Rates.FirstOrDefault().EffectiveDate));
        }
    }
}