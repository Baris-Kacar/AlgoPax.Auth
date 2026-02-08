using static Shared.Kernel.AlgoPax.MediatR.Abstractions.IAlgoPaxRequest;

namespace Shared.Kernel.AlgoPax.MediatR.Abstractions;

public interface IAlgoPaxCommand : IRequest<AlgoPaxUnit> { }
