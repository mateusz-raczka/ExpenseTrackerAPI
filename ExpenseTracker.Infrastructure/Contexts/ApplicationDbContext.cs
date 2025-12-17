using ExpenseTracker.Core.Entities;
using ExpenseTracker.Infrastructure.Extensions;
using ExpenseTracker.Infrastructure.Interceptors;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Contexts;

public class ApplicationDbContext : IdentityDbContext
{
    private readonly SaveChangesInterceptor _saveChangesInterceptor;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        SaveChangesInterceptor saveChangesInterceptor
    ) : base(options)
    {
        _saveChangesInterceptor = saveChangesInterceptor;
    }

    public DbSet<ExtendedIdentityUser> IdentityUsers { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<CurrencyType> CurrencyTypes { get; set; }
    public DbSet<CategoryBudget> CategoryBudgets { get; set; }
    public DbSet<TransactionMethod> TransationMethods { get; set; }
    public DbSet<Category> Category { get; set; }
    public DbSet<PeriodType> PeriodTypes { get; set; }
    public DbSet<Settings> Settings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.SeedRoles();
        modelBuilder.SeedCurrencyTypes();
        modelBuilder.SeedTransationMethods();
        modelBuilder.SeedPeriodTypes();

        // ExtendedIdentityUser
        modelBuilder.Entity<ExtendedIdentityUser>()
            .Navigation(e => e.Settings)
            .AutoInclude();

        // Settings
        modelBuilder.Entity<Settings>()
            .Navigation(e => e.CurrencyType)
            .AutoInclude();

        // Transaction
        modelBuilder.Entity<Transaction>()
            .Navigation(e => e.Category)
            .AutoInclude();

        modelBuilder.Entity<Transaction>()
            .Navigation(e => e.CurrencyType)
            .AutoInclude();

        modelBuilder.Entity<Transaction>()
            .Navigation(e => e.TransactionMethod)
            .AutoInclude();

        modelBuilder.Entity<Transaction>()
           .Property(t => t.Value)
           .HasPrecision(18, 2);

        // Category Budget
        modelBuilder.Entity<CategoryBudget>()
            .Navigation(e => e.Category)
            .AutoInclude();

        modelBuilder.Entity<CategoryBudget>()
            .Navigation(e => e.CurrencyType)
            .AutoInclude();

        modelBuilder.Entity<CategoryBudget>()
            .Navigation(e => e.PeriodType)
            .AutoInclude();

        modelBuilder.Entity<CategoryBudget>()
            .Property(c => c.MaxAmount)
            .HasPrecision(18, 2);

        // Period Type
        modelBuilder.Entity<PeriodType>()
           .Property(p => p.Name)
           .HasConversion<string>();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_saveChangesInterceptor);
    }
}