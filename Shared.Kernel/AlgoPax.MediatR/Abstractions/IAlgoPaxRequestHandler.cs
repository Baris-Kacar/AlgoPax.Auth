using static Shared.Kernel.AlgoPax.MediatR.Abstractions.IAlgoPaxRequest;

namespace Shared.Kernel.AlgoPax.MediatR.Abstractions;

public interface IAlgoPaxRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}