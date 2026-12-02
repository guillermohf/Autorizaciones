using Autorizaciones.Domain.Entidades;
using Mapster;

namespace Autorizaciones.Application.Autorizaciones;

public static class MappingConfig
{
    public static void Registrar()
    {
        TypeAdapterConfig<AutorizacionDetalle, AutorizacionDetalleDto>.NewConfig()
            .Map(d => d.TipoServicioNombre, s => s.TipoServicio.Nombre);

        TypeAdapterConfig<Autorizacion, AutorizacionDto>.NewConfig()
            .Map(d => d.AfiliadoNombre, s => s.Afiliado.Nombre)
            .Map(d => d.IntermediarioNombre, s => s.Intermediario.Nombre)
            .Map(d => d.PrestadorNombre, s => s.Prestador.Nombre)
            .Map(d => d.ContratanteNombre, s => s.Contratante.Nombre)
            .Map(d => d.Servicios, s => s.Detalles);
    }
}
