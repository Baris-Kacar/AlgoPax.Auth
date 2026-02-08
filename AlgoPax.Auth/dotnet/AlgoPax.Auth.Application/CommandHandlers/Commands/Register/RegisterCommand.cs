using AlgoPax.Auth.Application.DTOs.Register.Output;
using Shared.Kernel.AlgoPax.Result;
using static Shared.Kernel.AlgoPax.MediatR.Abstractions.IAlgoPaxRequest;

namespace AlgoPax.Auth.Application.CommandHandlers.Commands.Register;

public sealed record RegisterCommand(
    string email,
    string username,
    string password) : IRequest<Result<RegisterOutputDto>>;
