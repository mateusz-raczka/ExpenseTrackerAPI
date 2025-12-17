using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class TransactionMethodMapperProfiles : Profile
    {
        public TransactionMethodMapperProfiles()
        {
            CreateMap<TransactionMethod, TransactionMethodResponse>().ReverseMap();
        }
    }
}
