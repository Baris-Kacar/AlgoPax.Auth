using Microsoft.Extensions.DependencyInjection;
using Shared.Kernel.AlgoPax.Mapper;
using Shared.Kernel.AlgoPax.MediatR;
using System.Reflection;

namespace AlgoPax.Auth.Application.Extensions;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services
            .AddMediator(Assembly.GetExecutingAssembly())
            .AddMapper();
        return services;
    }
}
