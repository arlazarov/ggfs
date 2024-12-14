using AutoMapper;
using MediatR;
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

                // Проверяем, является ли TResponse обобщенным типом
                if (!typeof(TResponse).IsGenericType)
                {
                    _logger.LogWarning("Skipping mapping validation for " +
                                       "non-generic TResponse.");
                    continue;
                }

                var targetType =
                    typeof(TResponse).GetGenericArguments().FirstOrDefault();
                if (targetType == null)
                {
                    _logger.LogWarning(
                        "Target type for mapping not found. Skipping.");
                    continue;
                }

                try
                {
                    var mappedObject =
                        _mapper.Map(value, value.GetType(), targetType);
                    if (mappedObject == null)
                    {
                        _logger.LogError(
                            "Mapping failed: {DtoType} to {TargetType}",
                            value.GetType().Name, targetType.Name);
                        throw new InvalidOperationException(
                            $"Mapping from {value.GetType().Name} to {targetType.Name} resulted in null.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                                     "Error during mapping in pipeline for " +
                                         "{DtoType} -> {TargetType}",
                                     value.GetType().Name, targetType.Name);
                    throw;
                }
            }
        }

        return await next();
    }
}
