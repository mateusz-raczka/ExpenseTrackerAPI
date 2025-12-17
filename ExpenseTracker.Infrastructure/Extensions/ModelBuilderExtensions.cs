using ExpenseTracker.Core.Constants;
using ExpenseTracker.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Extensions;

public static class ModelBuilderExtensions
{
    public static void SeedRoles(this ModelBuilder builder)
    {
        var roles = new List<IdentityRole>
        {
            new(ApplicationRoles.USER),
            new(ApplicationRoles.OWNER),
            new(ApplicationRoles.ADMIN)
        };

        roles.ForEach(role => role.NormalizedName = role.Name.ToUpper());

        builder.Entity<IdentityRole>().HasData(roles);
    }

    public static void SeedCurrencyTypes(this ModelBuilder builder)
    {
        var currencyTypes = new List<CurrencyType>
        {
            new() { Id = Guid.NewGuid(), Name = "PLN" },
            new() { Id = Guid.NewGuid(), Name = "CHF" },
            new() { Id = Guid.NewGuid(), Name = "EUR" },
            new() { Id = Guid.NewGuid(), Name = "USD" },
            new() { Id = Guid.NewGuid(), Name = "UAH" },
        };

        builder.Entity<CurrencyType>().HasData(currencyTypes);
    }

    public static void SeedTransationMethods(this ModelBuilder builder)
    {
        var transationMethods = new List<TransactionMethod>
        {
            new() { Id = Guid.NewGuid(), Name = "Unknown" },
            new() { Id = Guid.NewGuid(), Name = "Card" },
            new() { Id = Guid.NewGuid(), Name = "Cash" },
        };

        builder.Entity<TransactionMethod>().HasData(transationMethods);
    }

    public static void SeedPeriodTypes(this ModelBuilder builder)
    {
        var periodTypes = Enum.GetValues<PeriodTypes>()
            .Select(p => new PeriodType
            {
                Id = Guid.NewGuid(),
                Name = p
            })
            .ToList();

        builder.Entity<PeriodType>().HasData(periodTypes);
    }
}