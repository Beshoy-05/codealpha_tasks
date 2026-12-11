using EventRegistration.Application.Common.Exceptions;
using FluentValidation;

namespace EventRegistration.Application.Common.Validation;

public static class ValidationExtensions
{
    public static async Task ValidateRequestAsync<T>(
        this IValidator<T> validator,
        T instance,
        CancellationToken cancellationToken = default)
    {
        var result = await validator.ValidateAsync(instance, cancellationToken);
        if (!result.IsValid)
        {
            throw new RequestValidationException(result.Errors);
        }
    }
}
