using AlgoPax.Auth.Domain.Abstractions.RepositoryAbstractions;
using AlgoPax.Auth.Domain.Abstractions.ServiceAbstractions;
using AlgoPax.Auth.Infrastructure.Constants;
using AlgoPax.Auth.Infrastructure.Repositories.Register;
using AlgoPax.Auth.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection.Emit;

namespace AlgoPax.Auth.Infrastructure.Extensions;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddInfrastructureDbContextServices(configuration)
            .AddCoreServices()
            .AddBusinessServices()
            .AddIdentityServices();
        return services;
    }

    public static IServiceCollection AddInfrastructureDbContextServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(configuration
                .GetConnectionString(ConfigurationConstants.AuthDb));

			options.UseOpenIddict<Guid>();
		});

        return services;
    }

    private static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        services.AddIdentity<IdentityUser<Guid>, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }

    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IAuthorizeService, AuthorizeService>();

        return services;
    }

    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        return services;
    }
}
