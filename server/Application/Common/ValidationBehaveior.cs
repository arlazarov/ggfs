using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Models;

namespace Application.Common;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ValidationBehavior<TRequest, TResponse>> _logger;

    public ValidationBehavior(
        IEnumerable<IValidator<TRequest>> validators,
        IServiceProvider serviceProvider,
        ILogger<ValidationBehavior<TRequest, TResponse>> logger)
    {
        _validators = validators;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();

        if (_validators.Any())
        {
            _logger.LogInformation("Validating {RequestType}", typeof(TRequest).Name);
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            failures.AddRange(validationResults.SelectMany(r => r.Errors).Where(f => f != null));
        }

        foreach (var property in request.GetType().GetProperties())
        {
            var value = property.GetValue(request);
            if (value is IDto dto)
            {
                _logger.LogInformation("Validating DTO {DtoType} inside {RequestType}", dto.GetType().Name, typeof(TRequest).Name);

                var dtoValidatorType = typeof(IValidator<>).MakeGenericType(dto.GetType());
                var dtoValidator = _serviceProvider.GetService(dtoValidatorType) as IValidator;

                if (dtoValidator != null)
                {
                    var validationResult = await dtoValidator.ValidateAsync(
                        new ValidationContext<object>(dto), cancellationToken);

                    failures.AddRange(validationResult.Errors);
                }
                else
                {
                    _logger.LogWarning("No validator found for DTO {DtoType}", dto.GetType().Name);
                }
            }
        }

        if (failures.Any())
        {
            _logger.LogWarning("Validation failed for {RequestType} with {ErrorCount} errors", typeof(TRequest).Name, failures.Count);

            var errors = new ValidationErrors(failures.Select(f => f.ErrorMessage));

            if (typeof(TResponse).IsGenericType &&
                typeof(TResponse).GetGenericTypeDefinition() == typeof(RequestResponse<>))
            {
                var responseType = typeof(TResponse).GetGenericArguments()[0];
                return CreateValidationResponse<TResponse>(responseType, errors);
            }

            throw new ValidationException(failures);
        }

        return await next();
    }

    private static TResponse CreateValidationResponse<TGenericResponse>(Type responseType, ValidationErrors errors)
    {
        var response = typeof(RequestResponse<>).MakeGenericType(responseType);
        return (TResponse)Activator.CreateInstance(response, false, errors, null)!;
    }
}
