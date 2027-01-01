using FypManagement.Application.Common;
using FypManagement.Application.Services;
using FypManagement.Infrastructure.Configuration;
using FypManagement.Infrastructure.Persistence;
using FypManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FypManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<FileStorageOptions>()
            .Bind(configuration.GetSection(FileStorageOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<EmailOptions>()
            .Bind(configuration.GetSection(EmailOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CorsOptions>()
            .Bind(configuration.GetSection(CorsOptions.SectionName));

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    sql.EnableRetryOnFailure(maxRetryCount: 3);
                });
            }
        });

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 10;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.AddSingleton<ISystemClock, SystemClock>();
        services.AddSingleton<IFileStorageService, LocalPrivateFileStorage>();
        services.AddSingleton<INotificationSender, ConsoleLogNotificationSender>();

        services.AddScoped<IAuditWriter, AuditWriter>();
        services.AddScoped<SeedDataService>();
        services.AddScoped<IAuthService, AuthAndAdminService>();
        services.AddScoped<IAcademicConfigService, AcademicConfigService>();
        services.AddScoped<IGroupService, GroupAndProposalService>();
        services.AddScoped<IProjectProposalService, GroupAndProposalService>();
        services.AddScoped<ISupervisorService, SupervisorAndMilestoneService>();
        services.AddScoped<IMilestoneService, SupervisorAndMilestoneService>();
        services.AddScoped<IDocumentService, DocumentAndEvaluationService>();
        services.AddScoped<IEvaluationService, DocumentAndEvaluationService>();
        services.AddScoped<INotificationAndReportService, NotificationAndReportService>();

        return services;
    }
}
