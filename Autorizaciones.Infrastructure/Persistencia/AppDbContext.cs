using Autorizaciones.Application.Abstracciones;
using Autorizaciones.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Infrastructure.Persistencia;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Autorizacion> Autorizaciones => Set<Autorizacion>();
    public DbSet<AutorizacionDetalle> AutorizacionesDetalle => Set<AutorizacionDetalle>();
    public DbSet<Afiliado> Afiliados => Set<Afiliado>();
    public DbSet<Intermediario> Intermediarios => Set<Intermediario>();
    public DbSet<Prestador> Prestadores => Set<Prestador>();
    public DbSet<Contratante> Contratantes => Set<Contratante>();
    public DbSet<TipoPrestador> TiposPrestadores => Set<TipoPrestador>();
    public DbSet<TipoServicio> TiposServicios => Set<TipoServicio>();
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        ConfigurarCatalogo<TipoPrestador>(mb, "TiposPrestadores");
        ConfigurarCatalogo<TipoServicio>(mb, "TiposServicios");
        ConfigurarCatalogo<Intermediario>(mb, "Intermediarios");
        ConfigurarCatalogo<Contratante>(mb, "Contratantes");

        mb.Entity<Afiliado>(e =>
        {
            e.ToTable("Afiliados");
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.Property(x => x.Documento).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Documento).IsUnique();
        });

        mb.Entity<Prestador>(e =>
        {
            e.ToTable("Prestadores");
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.HasOne(x => x.TipoPrestador).WithMany().HasForeignKey(x => x.TipoPrestadorId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Autorizacion>(e =>
        {
            e.ToTable("Autorizaciones", t =>
            {
                t.HasCheckConstraint("CK_Autorizaciones_Montos", "[MontoReclamado] >= 0 AND [MontoArs] >= 0 AND [MontoAfiliado] >= 0");
            });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.IdempotencyKey).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.IdempotencyKey).IsUnique();
            e.Property(x => x.Observaciones).HasMaxLength(500);
            e.Property(x => x.MontoReclamado).HasPrecision(18, 2);
            e.Property(x => x.MontoArs).HasPrecision(18, 2);
            e.Property(x => x.MontoAfiliado).HasPrecision(18, 2);
            e.Property(x => x.RowVersion).IsRowVersion();

            e.HasOne(x => x.Afiliado).WithMany().HasForeignKey(x => x.AfiliadoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Intermediario).WithMany().HasForeignKey(x => x.IntermediarioId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Prestador).WithMany().HasForeignKey(x => x.PrestadorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Contratante).WithMany().HasForeignKey(x => x.ContratanteId).OnDelete(DeleteBehavior.Restrict);

            e.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.AutorizacionId).OnDelete(DeleteBehavior.Cascade);
            e.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);

            // Indices pensados para los filtros del listado.
            e.HasIndex(x => new { x.AfiliadoId, x.FechaServicio });
            e.HasIndex(x => new { x.PrestadorId, x.FechaServicio });
            e.HasIndex(x => new { x.ContratanteId, x.FechaServicio });
            e.HasIndex(x => new { x.Estado, x.FechaCreacion });
        });

        mb.Entity<AutorizacionDetalle>(e =>
        {
            e.ToTable("AutorizacionesDetalle", t =>
            {
                t.HasCheckConstraint("CK_AutorizacionesDetalle_Montos", "[MontoReclamado] >= 0 AND [MontoArs] >= 0 AND [MontoAfiliado] >= 0");
            });
            e.Property(x => x.Descripcion).HasMaxLength(300);
            e.Property(x => x.MontoReclamado).HasPrecision(18, 2);
            e.Property(x => x.MontoArs).HasPrecision(18, 2);
            e.Property(x => x.MontoAfiliado).HasPrecision(18, 2);
            e.HasOne(x => x.TipoServicio).WithMany().HasForeignKey(x => x.TipoServicioId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.AutorizacionId);
        });

        mb.Entity<OutboxMessage>(e =>
        {
            e.ToTable("Outbox");
            e.Property(x => x.Tipo).HasMaxLength(100).IsRequired();
            e.Property(x => x.Payload).IsRequired();
            e.Property(x => x.Error).HasMaxLength(500);
            e.HasIndex(x => new { x.ProcesadoEn, x.CreadoEn });
        });

        SeedData.Aplicar(mb);
    }

    private static void ConfigurarCatalogo<T>(ModelBuilder mb, string tabla) where T : Catalogo
    {
        mb.Entity<T>(e =>
        {
            e.ToTable(tabla);
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Nombre).IsUnique();
        });
    }
}
