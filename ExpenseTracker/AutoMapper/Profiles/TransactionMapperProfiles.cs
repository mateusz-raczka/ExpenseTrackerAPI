using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.DTO.Request;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class TransactionMapperProfiles : Profile
    {
        public TransactionMapperProfiles() 
        {
            CreateMap<TransactionRequest, Transaction>().ReverseMap();
            CreateMap<Transaction, TransactionResponse>().ReverseMap();
        }
    }
}
