using Autorizaciones.Domain.Entidades;

namespace Autorizaciones.Application.Autorizaciones;

public record ServicioRequest(int TipoServicioId, string? Descripcion, decimal MontoReclamado);

public record AutorizacionRequest(
    int AfiliadoId, int IntermediarioId, int PrestadorId, int ContratanteId,
    DateOnly FechaServicio, string? Observaciones, List<ServicioRequest> Servicios);

public class AutorizacionDetalleDto
{
    public int Id { get; set; }
    public int TipoServicioId { get; set; }
    public string TipoServicioNombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal MontoReclamado { get; set; }
    public decimal MontoArs { get; set; }
    public decimal MontoAfiliado { get; set; }
}

public class AutorizacionDto
{
    public Guid Id { get; set; }
    public EstadoAutorizacion Estado { get; set; }
    public int AfiliadoId { get; set; }
    public string AfiliadoNombre { get; set; } = string.Empty;
    public int IntermediarioId { get; set; }
    public string IntermediarioNombre { get; set; } = string.Empty;
    public int PrestadorId { get; set; }
    public string PrestadorNombre { get; set; } = string.Empty;
    public int ContratanteId { get; set; }
    public string ContratanteNombre { get; set; } = string.Empty;
    public DateOnly FechaServicio { get; set; }
    public string? Observaciones { get; set; }
    public decimal MontoReclamado { get; set; }
    public decimal MontoArs { get; set; }
    public decimal MontoAfiliado { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public List<AutorizacionDetalleDto> Servicios { get; set; } = [];
}

public record AutorizacionResumenDto(
    Guid Id, EstadoAutorizacion Estado, string AfiliadoNombre, string PrestadorNombre,
    DateOnly FechaServicio, decimal MontoReclamado, decimal MontoArs, decimal MontoAfiliado,
    DateTime FechaCreacion);
