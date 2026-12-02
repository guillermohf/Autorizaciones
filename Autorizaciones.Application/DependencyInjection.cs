using Autorizaciones.Application.Autorizaciones;
using Autorizaciones.Application.Comun;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Autorizaciones.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(c =>
        {
            c.RegisterServicesFromAssembly(assembly);
            c.AddOpenBehavior(typeof(LoggingBehavior<,>));
            c.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<VerificadorReferencias>();
        MappingConfig.Registrar();

        return services;
    }
}
