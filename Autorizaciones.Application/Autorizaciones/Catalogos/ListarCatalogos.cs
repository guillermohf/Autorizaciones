using Autorizaciones.Application.Abstracciones;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Autorizaciones.Application.Catalogos;

public enum TipoCatalogo { Afiliados, Intermediarios, Prestadores, Contratantes, TiposPrestadores, TiposServicios }

public record CatalogoItemDto(int Id, string Nombre);

public record ListarCatalogoQuery(TipoCatalogo Tipo) : IRequest<IReadOnlyList<CatalogoItemDto>>;

public class ListarCatalogoHandler(IAppDbContext db, IMemoryCache cache)
    : IRequestHandler<ListarCatalogoQuery, IReadOnlyList<CatalogoItemDto>>
{
    public async Task<IReadOnlyList<CatalogoItemDto>> Handle(ListarCatalogoQuery q, CancellationToken ct)
    {
        // Los catalogos cambian poco: se cachean 10 minutos.
        var resultado = await cache.GetOrCreateAsync($"catalogo:{q.Tipo}", async entrada =>
        {
            entrada.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return await Consultar(q.Tipo, ct);
        });
        return resultado ?? [];
    }

    private async Task<IReadOnlyList<CatalogoItemDto>> Consultar(TipoCatalogo tipo, CancellationToken ct) => tipo switch
    {
        TipoCatalogo.Afiliados => await db.Afiliados.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new CatalogoItemDto(x.Id, x.Nombre)).ToListAsync(ct),
        TipoCatalogo.Intermediarios => await db.Intermediarios.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new CatalogoItemDto(x.Id, x.Nombre)).ToListAsync(ct),
        TipoCatalogo.Prestadores => await db.Prestadores.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new CatalogoItemDto(x.Id, x.Nombre)).ToListAsync(ct),
        TipoCatalogo.Contratantes => await db.Contratantes.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new CatalogoItemDto(x.Id, x.Nombre)).ToListAsync(ct),
        TipoCatalogo.TiposPrestadores => await db.TiposPrestadores.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new CatalogoItemDto(x.Id, x.Nombre)).ToListAsync(ct),
        TipoCatalogo.TiposServicios => await db.TiposServicios.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new CatalogoItemDto(x.Id, x.Nombre)).ToListAsync(ct),
        _ => []
    };
}
