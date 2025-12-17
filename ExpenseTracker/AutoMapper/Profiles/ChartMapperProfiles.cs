using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Models;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class ChartMapperProfiles : Profile
    {
        public ChartMapperProfiles()
        {
            CreateMap<ChartData, ChartDataResponse>()
                .ForMember(dest => dest.PeriodType, opt => opt.MapFrom(src => src.PeriodType.ToString()))
                .ReverseMap()
                .ForMember(dest => dest.PeriodType, opt => opt.MapFrom(src => Enum.Parse<PeriodTypes>(src.PeriodType, true)));

            CreateMap<ChartColumnData, ChartColumnDataResponse>()
                .ReverseMap();
        }
    }
}