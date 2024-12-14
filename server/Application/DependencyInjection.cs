using System.Reflection;
using Application.Common;
using Application.Services;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Dtos.Users;
using Shared.Interfaces;

namespace Application;

public static partial class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(typeof(UserDtoValidator).Assembly);
        services.AddTransient(typeof(IPipelineBehavior<, >),
                              typeof(ValidationBehavior<, >));
        services.AddTransient(typeof(IPipelineBehavior<, >),
                              typeof(MappingValidationBehavior<, >));
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddScoped<IDbValidator, DbValidator>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        return services;
    }
}
