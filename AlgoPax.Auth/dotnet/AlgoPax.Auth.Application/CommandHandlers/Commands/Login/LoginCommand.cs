using AlgoPax.Auth.Application.DTOs.Login.Ouput;
using Shared.Kernel.AlgoPax.Result;
using static Shared.Kernel.AlgoPax.MediatR.Abstractions.IAlgoPaxRequest;

namespace AlgoPax.Auth.Application.CommandHandlers.Commands.Login;

public sealed record LoginCommand(
	string email, string password) : IRequest<Result<LoginOutputDto>>;
