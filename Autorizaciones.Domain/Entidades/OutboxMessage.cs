using System.Text.Json;

namespace Autorizaciones.Domain.Entidades;

/// <summary>Mensaje pendiente de publicar (patron Outbox).</summary>
public class OutboxMessage
{
    private OutboxMessage() { }

    public Guid Id { get; private set; }
    public string Tipo { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime CreadoEn { get; private set; }
    public DateTime? ProcesadoEn { get; private set; }
    public int Intentos { get; private set; }
    public string? Error { get; private set; }

    public static OutboxMessage Crear(string tipo, object contenido) => new()
    {
        Id = Guid.CreateVersion7(),
        Tipo = tipo,
        Payload = JsonSerializer.Serialize(contenido),
        CreadoEn = DateTime.UtcNow
    };

    public void MarcarProcesado() { ProcesadoEn = DateTime.UtcNow; Error = null; }

    public void RegistrarFallo(string error)
    {
        Intentos++;
        Error = error.Length > 500 ? error[..500] : error;
    }
}
