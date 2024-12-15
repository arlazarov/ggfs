using Microsoft.Extensions.Logging;
using Shared.Models;

namespace Application.Common;

public class MappingValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IMapper _mapper;
    private readonly ILogger<MappingValidationBehavior<TRequest, TResponse>>
        _logger;

    public MappingValidationBehavior(
        IMapper mapper,
        ILogger<MappingValidationBehavior<TRequest, TResponse>> logger)
    {
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request,
                                        RequestHandlerDelegate<TResponse> next,
                                        CancellationToken cancellationToken)
    {
        foreach (var property in request.GetType().GetProperties())
        {
            var value = property.GetValue(request);

            if (value is IDto dto)
            {
                _logger.LogDebug("Validating mapping for DTO {DtoType}",
                                 dto.GetType().Name);

                if (!typeof(TResponse).IsGenericType)
                {
                    _logger.LogDebug("Skipping mapping validation for " +
                                     "non-generic TResponse.");
                    continue;
                }

                var targetType =
                    typeof(TResponse).GetGenericArguments().FirstOrDefault();
                if (targetType == null || targetType == typeof(IActionResult))
                {
                    _logger.LogDebug("Skipping mapping validation for target " +
                                     "type {TargetType}.",
                                     targetType?.Name ?? "Unknown");
                    continue;
                }

                try
                {
                    _mapper.Map(value, value.GetType(), targetType);
                }
                catch (AutoMapperMappingException ex)
                {
                    _logger.LogError(
                        ex,
                        "No mapping configuration found or mapping failed " +
                        "for {SourceType} -> {TargetType}.",
                        value.GetType().Name, targetType.Name);
                    throw new InvalidOperationException(
                        $"Mapping validation failed for {value.GetType().Name} -> {targetType.Name}",
                        ex);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Unexpected error during mapping validation for " +
                        "{SourceType} -> {TargetType}.",
                        value.GetType().Name, targetType.Name);
                    throw;
                }
            }
        }

        return await next();
    }
}
