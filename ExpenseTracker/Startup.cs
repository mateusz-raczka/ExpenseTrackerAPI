using ExpenseTracker.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Infrastructure.Contexts;
using ExpenseTracker.Application.Services;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Infrastructure.Interceptors;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Infrastructure.Repositories;

namespace ExpenseTracker;

public class Startup
{
    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        var connectionString = Configuration.GetConnectionString("DefaultConnection");

        #region Services
        services.AddScoped<ISessionStorageService, SessionStorageService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IRegisterService, RegisterService>();
        services.AddScoped<IInitializeUserService, InitializeUserService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICategoryBudgetService, CategoryBudgetService>();
        services.AddScoped<ITransactionMethodService, TransactionMethodService>();
        services.AddScoped<ICurrencyTypeService, CurrencyTypeService>();
        services.AddScoped<IPeriodTypeService, PeriodTypeService>();
        services.AddScoped<IChartService, ChartService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ICurrencyConversionService, CurrencyConversionService>();
        services.AddScoped<IReportService, ReportService>();
        #endregion

        #region Integration APIs Services
        services.AddHttpClient<INbpApiService, NbpApiService>();
        #endregion

        #region Interceptors
        services.AddTransient<SaveChangesInterceptor, SaveChangesInterceptor>();
        #endregion

        #region Repositories
        services.AddScoped<IGenericRepository<Transaction>, GenericRepository<Transaction>>();
        services.AddScoped<IGenericRepository<Category>, GenericRepository<Category>>();
        services.AddScoped<IGenericRepository<CategoryBudget>, GenericRepository<CategoryBudget>>();
        services.AddScoped<IGenericRepository<TransactionMethod>, GenericRepository<TransactionMethod>>();
        services.AddScoped<IGenericRepository<CurrencyType>, GenericRepository<CurrencyType>>();
        services.AddScoped<IGenericRepository<PeriodType>, GenericRepository<PeriodType>>();
        services.AddScoped<IGenericRepository<CurrencyType>, GenericRepository<CurrencyType>>();
        services.AddScoped<IGenericRepository<PeriodType>, GenericRepository<PeriodType>>();
        services.AddScoped<IGenericRepository<Settings>, GenericRepository<Settings>>();
        #endregion

        #region DbContext configuration
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString, options =>
            {
                options.EnableRetryOnFailure(3);
            });
        });
        #endregion

        #region Automapper configuration
        services.AddAutoMapper(typeof(Program));
        #endregion

        #region Identity configuration
        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.User.RequireUniqueEmail = false;
            options.Password.RequireNonAlphanumeric = false;
            options.SignIn.RequireConfirmedEmail = false;
        });

        services.AddIdentity<ExtendedIdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        #endregion

        #region Authentication configuration

        var jwtSecret = Configuration["JwtSettings:Secret"] ?? throw new ArgumentNullException("Cannot find JwtSettings:Secret in config file");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = Configuration["JwtSettings:Issuer"],
                    ValidAudience = Configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                };
            });

        var authorizationPolicy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .Build();

        services.AddAuthorization(o => o.DefaultPolicy = authorizationPolicy);

        #endregion

        services.AddHttpContextAccessor();
        services.AddLogging();
        services.AddControllers();
        services.AddMemoryCache();
        services.AddEndpointsApiExplorer();

        #region Swagger configuration
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "ExpenseTracker API", Version = "v1" });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter 'Bearer {your token here}' to authenticate."
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });
        #endregion
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseGlobalExceptionHandlingMiddleware();

        app.UseRouting();

        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        #region Cors
        app.UseCors(builder =>
        {
            builder.WithOrigins(Configuration["JwtSettings:Audience"] ?? throw new ArgumentNullException("Cannot get JwtSettings:Audience from config file"))
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
        #endregion

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSessionInitializationMiddleware();

        app.UseEndpoints(endpoints => { endpoints.MapControllers().RequireAuthorization(); });
    }
}
