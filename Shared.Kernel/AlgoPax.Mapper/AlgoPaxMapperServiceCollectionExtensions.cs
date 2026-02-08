using Microsoft.Extensions.DependencyInjection;
using Shared.Kernel.AlgoPax.Mapper.Abstractions;

namespace Shared.Kernel.AlgoPax.Mapper;

public static class AlgoPaxMapperServiceCollectionExtensions
{
    public static IServiceCollection AddMapper(this IServiceCollection services)
    {
        services.AddScoped<IAlgoPaxMapper, AlgoPaxMapper>();
        return services;
    }
}
