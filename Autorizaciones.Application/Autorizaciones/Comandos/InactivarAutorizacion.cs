using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Application.Comun;
using Autorizaciones.Domain.Entidades;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Application.Autorizaciones.Comandos;

public record InactivarAutorizacionCommand(Guid Id) : IRequest;

public class InactivarAutorizacionHandler(IAppDbContext db) : IRequestHandler<InactivarAutorizacionCommand>
{
    public async Task Handle(InactivarAutorizacionCommand cmd, CancellationToken ct)
    {
        var autorizacion = await db.Autorizaciones.FirstOrDefaultAsync(a => a.Id == cmd.Id, ct)
            ?? throw new NotFoundException($"No existe la autorización {cmd.Id}.");

        // Borrado logico: el registro se conserva para historico.
        if (!autorizacion.Inactivar()) return;

        db.Outbox.Add(OutboxMessage.Crear("autorizacion.inactivada", new { autorizacion.Id }));
        await db.SaveChangesAsync(ct);
    }
}
