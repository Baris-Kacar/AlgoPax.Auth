using AlgoPax.Auth.Application.DTOs.Authorize.Output;
using Shared.Kernel.AlgoPax.Result;
using static Shared.Kernel.AlgoPax.MediatR.Abstractions.IAlgoPaxRequest;

namespace AlgoPax.Auth.Application.CommandHandlers.Commands.Authorize;

public sealed record AuthorizeCommand(
	string responseType,
	string clientId,
	string redirectUri,
	string scope,
	string state,
	string codeChallenge,
	string codeChallengeMethod) : IRequest<Result<AuthorizeOutputDto>>;
