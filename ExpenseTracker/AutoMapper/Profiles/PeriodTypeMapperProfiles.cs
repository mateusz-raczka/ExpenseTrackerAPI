using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class PeriodTypeMapperProfiles : Profile
    {
        public PeriodTypeMapperProfiles()
        {
            CreateMap<PeriodType, PeriodTypeResponse>().ReverseMap();
        }
    }
}
