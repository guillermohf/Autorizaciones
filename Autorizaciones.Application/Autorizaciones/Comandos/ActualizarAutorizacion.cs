using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Application.Comun;
using Autorizaciones.Domain.Entidades;
using Autorizaciones.Domain.Servicios;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Application.Autorizaciones.Comandos;

public record ActualizarAutorizacionCommand(Guid Id, AutorizacionRequest Datos) : IRequest;

public class ActualizarAutorizacionValidator : AbstractValidator<ActualizarAutorizacionCommand>
{
    public ActualizarAutorizacionValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Datos).NotNull().SetValidator(new AutorizacionRequestValidator());
    }
}

public class ActualizarAutorizacionHandler(
    IAppDbContext db, VerificadorReferencias verificador, IPoliticaDistribucion politica)
    : IRequestHandler<ActualizarAutorizacionCommand>
{
    public async Task Handle(ActualizarAutorizacionCommand cmd, CancellationToken ct)
    {
        var autorizacion = await db.Autorizaciones
            .Include(a => a.Detalles)
            .FirstOrDefaultAsync(a => a.Id == cmd.Id, ct)
            ?? throw new NotFoundException($"No existe la autorización {cmd.Id}.");

        await verificador.VerificarAsync(cmd.Datos, ct);

        var d = cmd.Datos;
        autorizacion.Actualizar(
            d.AfiliadoId, d.IntermediarioId, d.PrestadorId, d.ContratanteId,
            d.FechaServicio, d.Observaciones,
            d.Servicios.Select(s => new ItemServicio(s.TipoServicioId, s.Descripcion, s.MontoReclamado)),
            politica);

        await db.SaveChangesAsync(ct);
    }
}
