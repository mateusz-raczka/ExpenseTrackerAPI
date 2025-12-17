using AutoMapper;
using ExpenseTracker.AutoMapper.Profiles;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.AutoMapper
{
    public static class AutoMapperConfiguration
    {
        public static MapperConfiguration Configure()
        {
            var config = new MapperConfiguration(x =>
            {
                x.AddProfile<AuthMapperProfiles>();
                x.AddProfile<LoginMapperProfiles>();
                x.AddProfile<NbpApiMapperProfiles>();
                x.AddProfile<RegisterMapperProfiles>();
                x.AddProfile<TokenMapperProfiles>();
                x.AddProfile<UserMapperProfiles>();
                x.AddProfile<TransactionMapperProfiles>();
                x.AddProfile<CategoryMapperProfiles>();
                x.AddProfile<TransactionMethodMapperProfiles>();
                x.AddProfile<CurrencyTypeMapperProfiles>();
                x.AddProfile<CategoryBudgetMapperProfiles>();
                x.AddProfile<PeriodTypeMapperProfiles>();
                x.AddProfile<ChartMapperProfiles>();
            });

            return config;
        }
    }
}
