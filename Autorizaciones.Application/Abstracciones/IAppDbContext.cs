using Autorizaciones.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Application.Abstracciones;

public interface IAppDbContext
{
    DbSet<Autorizacion> Autorizaciones { get; }
    DbSet<Afiliado> Afiliados { get; }
    DbSet<Intermediario> Intermediarios { get; }
    DbSet<Prestador> Prestadores { get; }
    DbSet<Contratante> Contratantes { get; }
    DbSet<TipoPrestador> TiposPrestadores { get; }
    DbSet<TipoServicio> TiposServicios { get; }
    DbSet<OutboxMessage> Outbox { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
