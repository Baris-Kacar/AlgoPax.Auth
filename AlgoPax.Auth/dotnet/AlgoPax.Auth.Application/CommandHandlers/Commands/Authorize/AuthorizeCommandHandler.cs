using AlgoPax.Auth.Application.DTOs.Authorize.Output;
using AlgoPax.Auth.Domain.Abstractions.ServiceAbstractions;
using Shared.Kernel.AlgoPax.Mapper.Abstractions;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;
using Shared.Kernel.AlgoPax.Result;

namespace AlgoPax.Auth.Application.CommandHandlers.Commands.Authorize;

public class AuthorizeCommandHandler(
    IAuthorizeService authorizeService,
    IAlgoPaxMapper mapper
	)
    : IAlgoPaxRequestHandler<AuthorizeCommand, Result<AuthorizeOutputDto>>
{
    public async Task<Result<AuthorizeOutputDto>> HandleAsync(
        AuthorizeCommand request, 
        CancellationToken cancellationToken)
    {
		return null;
    }
}
