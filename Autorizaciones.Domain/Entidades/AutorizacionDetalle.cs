namespace Autorizaciones.Domain.Entidades;

public class AutorizacionDetalle
{
    private AutorizacionDetalle() { }

    internal AutorizacionDetalle(int tipoServicioId, string? descripcion,
        decimal montoReclamado, decimal montoArs, decimal montoAfiliado)
    {
        TipoServicioId = tipoServicioId;
        Descripcion = descripcion;
        MontoReclamado = montoReclamado;
        MontoArs = montoArs;
        MontoAfiliado = montoAfiliado;
    }

    public int Id { get; private set; }
    public Guid AutorizacionId { get; private set; }
    public int TipoServicioId { get; private set; }
    public TipoServicio TipoServicio { get; private set; } = null!;
    public string? Descripcion { get; private set; }
    public decimal MontoReclamado { get; private set; }
    public decimal MontoArs { get; private set; }
    public decimal MontoAfiliado { get; private set; }
}
