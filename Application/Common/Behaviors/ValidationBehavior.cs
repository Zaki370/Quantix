using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;
using MediatR;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
    TRequest request,
    RequestHandlerDelegate<TResponse> next,
    CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            // ErrorCode aus FluentValidation holen (string)
            var firstErrorCodeString = failures.First().ErrorCode;

            // String → ErrorCode Enum (mit Fallback)
            var errorCode = ErrorCode.VALIDATION_ERROR.Code(firstErrorCodeString);

            // Die eigene Exception werfen
            var ex = new Application.Common.Exceptions.ValidationException(errorCode)
            {
                Errors = failures
                    .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                    .ToDictionary(g => g.Key, g => g.ToArray())
            };

            throw ex;
        }

        return await next();
    }

}
