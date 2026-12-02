using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Domain.Servicios;
using Autorizaciones.Infrastructure.Mensajeria;
using Autorizaciones.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Autorizaciones.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(
            config.GetConnectionString("Default"),
            sql => sql.EnableRetryOnFailure(maxRetryCount: 5))); // reintentos ante fallos transitorios

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddMemoryCache();

        
        var porcentajeArs = config.GetValue("ReglasNegocio:PorcentajeArs", 0.70m);
        services.AddSingleton<IPoliticaDistribucion>(new PoliticaDistribucionPorcentual(porcentajeArs));

        services.AddScoped<IMessagePublisher, LogMessagePublisher>();
        services.AddHostedService<OutboxProcessor>();

        services.AddHealthChecks().AddDbContextCheck<AppDbContext>("sqlserver");
        return services;
    }
}
