namespace Shared.Kernel.AlgoPax.MediatR.Abstractions;

public interface IAlgoPaxPipelineBehavior<TRequest, TResponse>
    where TRequest : IAlgoPaxRequest.IRequest<TResponse>
{
    Task<TResponse> HandleAsync(
        TRequest request,
        CancellationToken cancellationToken,
        Func<Task<TResponse>> next);
}
