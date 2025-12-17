using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.DTO.Request;
using ExpenseTracker.DTO.Response;

namespace ExpenseTracker.AutoMapper.Profiles
{
    public class CategoryMapperProfiles : Profile
    {
        public CategoryMapperProfiles() 
        {
            CreateMap<CategoryRequest, Category>().ReverseMap();
            CreateMap<Category, CategoryResponse>().ReverseMap();
        }
    }
}
