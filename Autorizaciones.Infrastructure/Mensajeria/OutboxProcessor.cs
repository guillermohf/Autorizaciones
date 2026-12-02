using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Autorizaciones.Infrastructure.Mensajeria;

/// <summary>Lee mensajes pendientes del Outbox y los publica (entrega al menos una vez).</summary>
public class OutboxProcessor(IServiceScopeFactory scopes, ILogger<OutboxProcessor> logger) : BackgroundService
{
    private const int MaxIntentos = 5;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcesarAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error procesando el outbox");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    public async Task ProcesarAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var publicador = scope.ServiceProvider.GetRequiredService<IMessagePublisher>();

        var pendientes = await db.Outbox
            .Where(o => o.ProcesadoEn == null && o.Intentos < MaxIntentos)
            .OrderBy(o => o.CreadoEn)
            .Take(20)
            .ToListAsync(ct);

        foreach (var mensaje in pendientes)
        {
            try
            {
                await publicador.PublicarAsync(mensaje.Tipo, mensaje.Payload, ct);
                mensaje.MarcarProcesado();
            }
            catch (Exception ex)
            {
                mensaje.RegistrarFallo(ex.Message);
                logger.LogWarning(ex, "Fallo publicando mensaje {Id}", mensaje.Id);
            }
        }

        if (pendientes.Count > 0) await db.SaveChangesAsync(ct);
    }
}
