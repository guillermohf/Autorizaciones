using Autorizaciones.Domain.Excepciones;
using Autorizaciones.Domain.Servicios;

namespace Autorizaciones.Domain.Entidades;

public enum EstadoAutorizacion { Activa = 1, Inactiva = 2 }

public readonly record struct ItemServicio(int TipoServicioId, string? Descripcion, decimal MontoReclamado);

public class Autorizacion
{
    private readonly List<AutorizacionDetalle> _detalles = [];

    private Autorizacion() { }

    public Guid Id { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public EstadoAutorizacion Estado { get; private set; }

    public int AfiliadoId { get; private set; }
    public int IntermediarioId { get; private set; }
    public int PrestadorId { get; private set; }
    public int ContratanteId { get; private set; }
    public Afiliado Afiliado { get; private set; } = null!;
    public Intermediario Intermediario { get; private set; } = null!;
    public Prestador Prestador { get; private set; } = null!;
    public Contratante Contratante { get; private set; } = null!;

    public DateOnly FechaServicio { get; private set; }
    public string? Observaciones { get; private set; }

    public decimal MontoReclamado { get; private set; }
    public decimal MontoArs { get; private set; }
    public decimal MontoAfiliado { get; private set; }

    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public IReadOnlyCollection<AutorizacionDetalle> Detalles => _detalles;

    public static Autorizacion Crear(
        string idempotencyKey, int afiliadoId, int intermediarioId, int prestadorId, int contratanteId,
        DateOnly fechaServicio, string? observaciones, IEnumerable<ItemServicio> servicios,
        IPoliticaDistribucion politica)
    {
        var autorizacion = new Autorizacion
        {
            Id = Guid.CreateVersion7(),
            IdempotencyKey = idempotencyKey,
            Estado = EstadoAutorizacion.Activa,
            FechaCreacion = DateTime.UtcNow
        };
        autorizacion.AsignarDatos(afiliadoId, intermediarioId, prestadorId, contratanteId, fechaServicio, observaciones);
        autorizacion.AsignarServicios(servicios, politica);
        return autorizacion;
    }

    public void Actualizar(
        int afiliadoId, int intermediarioId, int prestadorId, int contratanteId,
        DateOnly fechaServicio, string? observaciones, IEnumerable<ItemServicio> servicios,
        IPoliticaDistribucion politica)
    {
        if (Estado == EstadoAutorizacion.Inactiva)
            throw new DomainException("No se puede modificar una autorización inactiva.");

        AsignarDatos(afiliadoId, intermediarioId, prestadorId, contratanteId, fechaServicio, observaciones);
        AsignarServicios(servicios, politica);
        FechaActualizacion = DateTime.UtcNow;
    }

    /// <returns>true si cambio el estado; false si ya estaba inactiva.</returns>
    public bool Inactivar()
    {
        if (Estado == EstadoAutorizacion.Inactiva) return false;
        Estado = EstadoAutorizacion.Inactiva;
        FechaActualizacion = DateTime.UtcNow;
        return true;
    }

    private void AsignarDatos(int afiliadoId, int intermediarioId, int prestadorId, int contratanteId,
        DateOnly fechaServicio, string? observaciones)
    {
        AfiliadoId = afiliadoId;
        IntermediarioId = intermediarioId;
        PrestadorId = prestadorId;
        ContratanteId = contratanteId;
        FechaServicio = fechaServicio;
        Observaciones = observaciones;
    }

    private void AsignarServicios(IEnumerable<ItemServicio> servicios, IPoliticaDistribucion politica)
    {
        var items = servicios.ToList();
        if (items.Count == 0)
            throw new DomainException("La autorización debe tener al menos un servicio.");
        if (items.Any(i => i.MontoReclamado <= 0))
            throw new DomainException("Los montos reclamados deben ser mayores que cero.");

        _detalles.Clear();
        foreach (var item in items)
        {
            var d = politica.Calcular(item.MontoReclamado);
            _detalles.Add(new AutorizacionDetalle(item.TipoServicioId, item.Descripcion,
                item.MontoReclamado, d.MontoArs, d.MontoAfiliado));
        }

        MontoReclamado = _detalles.Sum(d => d.MontoReclamado);
        MontoArs = _detalles.Sum(d => d.MontoArs);
        MontoAfiliado = _detalles.Sum(d => d.MontoAfiliado);
    }
}
