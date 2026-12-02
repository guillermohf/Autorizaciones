using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Domain.Entidades;
using Autorizaciones.Domain.Servicios;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Application.Autorizaciones.Comandos;

public record CrearAutorizacionCommand(string IdempotencyKey, AutorizacionRequest Datos)
    : IRequest<CrearAutorizacionResult>;

public record CrearAutorizacionResult(Guid Id, bool Creada);

public class CrearAutorizacionValidator : AbstractValidator<CrearAutorizacionCommand>
{
    public CrearAutorizacionValidator()
    {
        RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Datos).NotNull().SetValidator(new AutorizacionRequestValidator());
    }
}

public class CrearAutorizacionHandler(
    IAppDbContext db, VerificadorReferencias verificador, IPoliticaDistribucion politica)
    : IRequestHandler<CrearAutorizacionCommand, CrearAutorizacionResult>
{
    public async Task<CrearAutorizacionResult> Handle(CrearAutorizacionCommand cmd, CancellationToken ct)
    {
        // Idempotencia: si ya se proceso esta llave devolvemos lo mismo.
        var existente = await BuscarIdAsync(cmd.IdempotencyKey, ct);
        if (existente is not null) return new(existente.Value, false);

        await verificador.VerificarAsync(cmd.Datos, ct);

        var d = cmd.Datos;
        var autorizacion = Autorizacion.Crear(
            cmd.IdempotencyKey, d.AfiliadoId, d.IntermediarioId, d.PrestadorId, d.ContratanteId,
            d.FechaServicio, d.Observaciones,
            d.Servicios.Select(s => new ItemServicio(s.TipoServicioId, s.Descripcion, s.MontoReclamado)),
            politica);

        db.Autorizaciones.Add(autorizacion);
        db.Outbox.Add(OutboxMessage.Crear("autorizacion.registrada", new
        {
            autorizacion.Id,
            autorizacion.AfiliadoId,
            autorizacion.PrestadorId,
            autorizacion.MontoReclamado,
            autorizacion.MontoArs,
            autorizacion.MontoAfiliado,
            autorizacion.FechaCreacion
        }));

        try
        {
            // Autorizacion + outbox se guardan en una sola transaccion.
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Dos solicitudes simultaneas con la misma llave: el indice unico deja pasar solo una.
            var id = await BuscarIdAsync(cmd.IdempotencyKey, ct);
            if (id is null) throw;
            return new(id.Value, false);
        }

        return new(autorizacion.Id, true);
    }

    private async Task<Guid?> BuscarIdAsync(string key, CancellationToken ct) =>
        await db.Autorizaciones.AsNoTracking()
            .Where(a => a.IdempotencyKey == key)
            .Select(a => (Guid?)a.Id)
            .FirstOrDefaultAsync(ct);
}
