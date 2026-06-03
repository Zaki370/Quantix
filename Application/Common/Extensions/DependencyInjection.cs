using Application.Common.Behaviors;
using Application.Common.Models;
using Application.Common.Queries;
using Application.Features.Users.Dtos;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application.Common.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.RegisterGenericHandlers = false;
        });

        // GenericFilterQueryHandler<TEntity>  →  PagedResult<TEntity>  (entity-only)
        var domainAssembly = typeof(Domain.Entities.Brand).Assembly;
        var entityTypes = domainAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null
                        && t.Namespace.StartsWith("Domain.Entities"));

        foreach (var entityType in entityTypes)
        {
            var requestType      = typeof(GenericFilterQuery<>).MakeGenericType(entityType);
            var responseType     = typeof(PagedResult<>).MakeGenericType(entityType);
            var handlerInterface = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);
            var handlerImpl      = typeof(GenericFilterQueryHandler<>).MakeGenericType(entityType);
            services.AddTransient(handlerInterface, handlerImpl);
        }

        // GenericFilterQueryHandler<TEntity, TDto>  →  PagedResult<TDto>  (mit AutoMapper)
        RegisterMappedFilterHandler<User, UserResponseDto>(services);

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LicenseValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // AutoMapper
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        return services;
    }

    private static void RegisterMappedFilterHandler<TEntity, TDto>(IServiceCollection services)
        where TEntity : class
        where TDto    : class
    {
        var requestType      = typeof(GenericFilterQuery<TEntity, TDto>);
        var responseType     = typeof(PagedResult<TDto>);
        var handlerInterface = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);
        var handlerImpl      = typeof(GenericFilterQueryHandler<TEntity, TDto>);
        services.AddTransient(handlerInterface, handlerImpl);
    }
}
