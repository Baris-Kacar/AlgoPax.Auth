using static Shared.Kernel.AlgoPax.MediatR.Abstractions.IAlgoPaxRequest;

namespace Shared.Kernel.AlgoPax.MediatR.Abstractions;

public interface IAlgoPaxMediator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}