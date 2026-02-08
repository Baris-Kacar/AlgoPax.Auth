using Microsoft.Extensions.DependencyInjection;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;

namespace Shared.Kernel.AlgoPax.MediatR;

public sealed class AlgoPaxSender(IServiceProvider serviceProvider) : IAlgoPaxMediator
{
    public async Task<TResponse> Send<TResponse>(
        IAlgoPaxRequest.IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();
        var responseType = typeof(TResponse);

        var handlerType = typeof(IAlgoPaxRequestHandler<,>).MakeGenericType(requestType, responseType);
        var handler = serviceProvider.GetRequiredService(handlerType);

        var behaviorType = typeof(IAlgoPaxPipelineBehavior<,>).MakeGenericType(requestType, responseType);
        var behaviors = serviceProvider.GetServices(behaviorType).ToArray();

        Task<TResponse> InvokeHandler() =>
            (Task<TResponse>)handlerType
                .GetMethod("HandleAsync")!
                .Invoke(handler, new object[] { request, cancellationToken })!;

        Func<Task<TResponse>> handle = InvokeHandler;

        foreach (var behavior in behaviors.Reverse())
        {
            if (behavior is not null)
            {
                var method = behavior.GetType().GetMethod("HandleAsync")!;
                var next = handle;
                handle = () => (Task<TResponse>)method.Invoke(
                    behavior,
                    new object[] { request, cancellationToken, next })!;
            }
        }

        return await handle();
    }
}
