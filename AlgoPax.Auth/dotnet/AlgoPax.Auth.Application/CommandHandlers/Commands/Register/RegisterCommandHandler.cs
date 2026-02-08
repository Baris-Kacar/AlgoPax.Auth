using AlgoPax.Auth.Application.DTOs.Register.Output;
using AlgoPax.Auth.Domain.Abstractions.RepositoryAbstractions;
using AlgoPax.Auth.Domain.Entities;
using Shared.Kernel.AlgoPax.Mapper.Abstractions;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;
using Shared.Kernel.AlgoPax.Result;

namespace AlgoPax.Auth.Application.CommandHandlers.Commands.Register;

public class RegisterCommandHandler(
    IUserRepository userRepository,
    IAlgoPaxMapper mapper
    ) : IAlgoPaxRequestHandler<RegisterCommand, Result<RegisterOutputDto>>
{
    public async Task<Result<RegisterOutputDto>> HandleAsync(RegisterCommand request, CancellationToken cancellationToken)
    {
        var result = await userRepository.CreateUserAsync(request.email, request.username, request.password);
        var user = mapper.Map<UserEntity, RegisterOutputDto>(result);
        return user;
    }
}
