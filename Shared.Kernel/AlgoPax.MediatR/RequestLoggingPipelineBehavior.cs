using Shared.Kernel.AlgoPax.MediatR.Abstractions;

namespace Shared.Kernel.AlgoPax.MediatR;

internal sealed class RequestLoggingPipelineBehavior<TRequest, TResponse>
    : IAlgoPaxPipelineBehavior<TRequest, TResponse>
    where TRequest : IAlgoPaxRequest.IRequest<TResponse>
{

    public RequestLoggingPipelineBehavior()
    {
    }

    public async Task<TResponse> HandleAsync(
        TRequest request,
        CancellationToken cancellationToken,
        Func<Task<TResponse>> next)
    {
        var requestName = typeof(TRequest).Name;

        try
        {
            var response = await next();
            return response;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
