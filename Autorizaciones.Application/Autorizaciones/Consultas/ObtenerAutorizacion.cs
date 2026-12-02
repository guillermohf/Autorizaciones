using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Application.Comun;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Application.Autorizaciones.Consultas;

public record ObtenerAutorizacionQuery(Guid Id) : IRequest<AutorizacionDto>;

public class ObtenerAutorizacionHandler(IAppDbContext db) : IRequestHandler<ObtenerAutorizacionQuery, AutorizacionDto>
{
    public async Task<AutorizacionDto> Handle(ObtenerAutorizacionQuery q, CancellationToken ct)
    {
        var autorizacion = await db.Autorizaciones.AsNoTracking()
            .Include(a => a.Afiliado)
            .Include(a => a.Intermediario)
            .Include(a => a.Prestador)
            .Include(a => a.Contratante)
            .Include(a => a.Detalles).ThenInclude(d => d.TipoServicio)
            .FirstOrDefaultAsync(a => a.Id == q.Id, ct)
            ?? throw new NotFoundException($"No existe la autorización {q.Id}.");

        return autorizacion.Adapt<AutorizacionDto>();
    }
}
