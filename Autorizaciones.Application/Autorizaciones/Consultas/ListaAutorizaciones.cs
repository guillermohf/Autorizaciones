using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Application.comun;
using Autorizaciones.Application.Comun;
using Autorizaciones.Domain.Entidades;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Application.Autorizaciones.Consultas;

public class ListarAutorizacionesQuery : IRequest<PaginaResultado<AutorizacionResumenDto>>
{
    public int? AfiliadoId { get; init; }
    public int? PrestadorId { get; init; }
    public int? ContratanteId { get; init; }
    public int? IntermediarioId { get; init; }
    public EstadoAutorizacion? Estado { get; init; }
    public DateOnly? Desde { get; init; }
    public DateOnly? Hasta { get; init; }
    public int Pagina { get; init; } = 1;
    public int TamanoPagina { get; init; } = 20;
}

public class ListarAutorizacionesValidator : AbstractValidator<ListarAutorizacionesQuery>
{
    public ListarAutorizacionesValidator()
    {
        RuleFor(x => x.Pagina).GreaterThanOrEqualTo(1);
        RuleFor(x => x.TamanoPagina).InclusiveBetween(1, 100);
        RuleFor(x => x).Must(x => x.Desde is null || x.Hasta is null || x.Desde <= x.Hasta)
            .WithMessage("'Desde' no puede ser mayor que 'Hasta'.");
    }
}

public class ListarAutorizacionesHandler(IAppDbContext db)
    : IRequestHandler<ListarAutorizacionesQuery, PaginaResultado<AutorizacionResumenDto>>
{
    public async Task<PaginaResultado<AutorizacionResumenDto>> Handle(ListarAutorizacionesQuery q, CancellationToken ct)
    {
        var consulta = db.Autorizaciones.AsNoTracking().AsQueryable();

        if (q.AfiliadoId is not null) consulta = consulta.Where(a => a.AfiliadoId == q.AfiliadoId);
        if (q.PrestadorId is not null) consulta = consulta.Where(a => a.PrestadorId == q.PrestadorId);
        if (q.ContratanteId is not null) consulta = consulta.Where(a => a.ContratanteId == q.ContratanteId);
        if (q.IntermediarioId is not null) consulta = consulta.Where(a => a.IntermediarioId == q.IntermediarioId);
        if (q.Estado is not null) consulta = consulta.Where(a => a.Estado == q.Estado);
        if (q.Desde is not null) consulta = consulta.Where(a => a.FechaServicio >= q.Desde);
        if (q.Hasta is not null) consulta = consulta.Where(a => a.FechaServicio <= q.Hasta);

        var total = await consulta.CountAsync(ct);

        // Proyeccion directa: no carga detalles ni entidades completas, solo lo que se muestra.
        var items = await consulta
            .OrderByDescending(a => a.FechaCreacion).ThenByDescending(a => a.Id)
            .Skip((q.Pagina - 1) * q.TamanoPagina).Take(q.TamanoPagina)
            .Select(a => new AutorizacionResumenDto(
                a.Id, a.Estado, a.Afiliado.Nombre, a.Prestador.Nombre, a.FechaServicio,
                a.MontoReclamado, a.MontoArs, a.MontoAfiliado, a.FechaCreacion))
            .ToListAsync(ct);

        return new PaginaResultado<AutorizacionResumenDto>(items, q.Pagina, q.TamanoPagina, total);
    }
}
