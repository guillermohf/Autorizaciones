namespace Autorizaciones.Application.Abstracciones;

public interface IMessagePublisher
{
    Task PublicarAsync(string tipo, string payload, CancellationToken ct);
}
