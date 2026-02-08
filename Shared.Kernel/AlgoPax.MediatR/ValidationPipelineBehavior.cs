using FluentValidation;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;

namespace Shared.Kernel.AlgoPax.MediatR;

public sealed class ValidationPipelineBehavior<TRequest, TResponse>
    : IAlgoPaxPipelineBehavior<TRequest, TResponse>
    where TRequest : IAlgoPaxRequest.IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationPipelineBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> HandleAsync(
        TRequest request,
        CancellationToken cancellationToken,
        Func<Task<TResponse>> next)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var validationTasks = _validators
                .Select(v => v.ValidateAsync(context, cancellationToken))
                .ToArray();

            var results = await Task.WhenAll(validationTasks);

            var failures = results
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}