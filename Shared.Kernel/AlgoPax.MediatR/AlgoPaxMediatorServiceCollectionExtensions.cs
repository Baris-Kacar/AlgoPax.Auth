using Microsoft.Extensions.DependencyInjection;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;
using System.Reflection;

namespace Shared.Kernel.AlgoPax.MediatR;

public static class AlgoPaxMediatorServiceCollectionExtensions
{
    public static IServiceCollection AddMediator(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddScoped<IAlgoPaxMediator, AlgoPaxSender>();

        services.AddScoped(typeof(IAlgoPaxPipelineBehavior<,>), typeof(RequestLoggingPipelineBehavior<,>));

        services.AddScoped(typeof(IAlgoPaxPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>));

        var handlerInterface = typeof(IAlgoPaxRequestHandler<,>);
        foreach (var assembly in assemblies)
        {
            var handlers = assembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface)
                .SelectMany(t => t.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface)
                    .Select(i => new { Interface = i, Implementation = t }));

            handlers.ToList().ForEach(h => services.AddScoped(h.Interface, h.Implementation));
        }

        return services;
    }
}
