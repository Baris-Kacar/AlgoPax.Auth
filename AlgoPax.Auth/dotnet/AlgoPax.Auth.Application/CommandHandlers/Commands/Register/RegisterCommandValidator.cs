using FluentValidation;

namespace AlgoPax.Auth.Application.CommandHandlers.Commands.Register;

public sealed class RegisterCommandValidator
    : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {

    }
}
