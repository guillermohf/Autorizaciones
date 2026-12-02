using Autorizaciones.Application.Abstracciones;
using Microsoft.Extensions.Logging;

namespace Autorizaciones.Infrastructure.Mensajeria;

/// <summary>
/// Publicador por defecto: solo registra el evento. Para integrar con otros sistemas
/// se reemplaza por una implementacion de RabbitMQ sin tocar el resto de la solucion.
/// </summary>
public class LogMessagePublisher(ILogger<LogMessagePublisher> logger) : IMessagePublisher
{
    public Task PublicarAsync(string tipo, string payload, CancellationToken ct)
    {
        logger.LogInformation("Evento publicado {Tipo}: {Payload}", tipo, payload);
        return Task.CompletedTask;
    }
}
