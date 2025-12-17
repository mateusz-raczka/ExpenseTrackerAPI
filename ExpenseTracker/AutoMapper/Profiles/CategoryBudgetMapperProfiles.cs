using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Models;
using ExpenseTracker.DTO.Request;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class CategoryBudgetMapperProfiles : Profile
    {
        public CategoryBudgetMapperProfiles() 
        {
            CreateMap<CategoryBudget, CategoryBudgetResponse>().ReverseMap();
            CreateMap<CategoryBudgetRequest, CategoryBudget>().ReverseMap();
            CreateMap<CategoryBudgetCalculated, CategoryBudgetResponse>().ReverseMap();
            CreateMap<CategoryBudget, CategoryBudgetCalculated>().ReverseMap();
        }
    }
}
