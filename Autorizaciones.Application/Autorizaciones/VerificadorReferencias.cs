using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Application.Comun;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Application.Autorizaciones;

/// <summary>Valida que afiliado, prestador, etc. existan antes de guardar.</summary>
public class VerificadorReferencias(IAppDbContext db)
{
    public async Task VerificarAsync(AutorizacionRequest r, CancellationToken ct)
    {
        var faltantes = new List<string>();

        if (!await db.Afiliados.AnyAsync(x => x.Id == r.AfiliadoId && x.Activo, ct))
            faltantes.Add($"Afiliado {r.AfiliadoId}");
        if (!await db.Intermediarios.AnyAsync(x => x.Id == r.IntermediarioId, ct))
            faltantes.Add($"Intermediario {r.IntermediarioId}");
        if (!await db.Prestadores.AnyAsync(x => x.Id == r.PrestadorId && x.Activo, ct))
            faltantes.Add($"Prestador {r.PrestadorId}");
        if (!await db.Contratantes.AnyAsync(x => x.Id == r.ContratanteId, ct))
            faltantes.Add($"Contratante {r.ContratanteId}");

        var tipos = r.Servicios.Select(s => s.TipoServicioId).Distinct().ToList();
        var encontrados = await db.TiposServicios.Where(t => tipos.Contains(t.Id)).Select(t => t.Id).ToListAsync(ct);
        faltantes.AddRange(tipos.Except(encontrados).Select(id => $"Tipo de servicio {id}"));

        if (faltantes.Count > 0) throw new ReferenciaInexistenteException(faltantes);
    }
}
