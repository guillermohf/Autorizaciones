using Autorizaciones.Application.Autorizaciones;
using Autorizaciones.Application.Autorizaciones.Comandos;
using Autorizaciones.Application.Autorizaciones.Consultas;
using Autorizaciones.Application.Comun;
using Autorizaciones.Domain.Entidades;
using Autorizaciones.Domain.Servicios;
using Autorizaciones.Infrastructure.Persistencia;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Autorizaciones.Tests;

public class HandlersTests
{
    private static readonly IPoliticaDistribucion Politica = new PoliticaDistribucionPorcentual();

    private static AppDbContext NuevoContexto()
    {
        var opciones = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(opciones);
        db.Database.EnsureCreated(); // carga los catalogos semilla
        return db;
    }

    private static AutorizacionRequest Solicitud(int afiliadoId = 1, int prestadorId = 1, decimal monto = 1000m) =>
        new(afiliadoId, 1, prestadorId, 1, new DateOnly(2026, 3, 1), "ok",
            [new ServicioRequest(1, "Consulta", monto)]);

    private static CrearAutorizacionHandler CrearHandler(AppDbContext db) =>
        new(db, new VerificadorReferencias(db), Politica);

    [Fact]
    public async Task Crear_guarda_la_autorizacion_y_el_evento_en_el_outbox()
    {
        await using var db = NuevoContexto();

        var r = await CrearHandler(db).Handle(new CrearAutorizacionCommand("k1", Solicitud()), default);

        r.Creada.Should().BeTrue();
        var guardada = await db.Autorizaciones.Include(a => a.Detalles).SingleAsync();
        guardada.MontoArs.Should().Be(700m);
        guardada.MontoAfiliado.Should().Be(300m);
        (await db.Outbox.CountAsync(o => o.Tipo == "autorizacion.registrada")).Should().Be(1);
    }

    [Fact]
    public async Task Repetir_la_misma_llave_no_duplica()
    {
        await using var db = NuevoContexto();
        var handler = CrearHandler(db);

        var primera = await handler.Handle(new CrearAutorizacionCommand("k1", Solicitud()), default);
        var segunda = await handler.Handle(new CrearAutorizacionCommand("k1", Solicitud()), default);

        segunda.Creada.Should().BeFalse();
        segunda.Id.Should().Be(primera.Id);
        (await db.Autorizaciones.CountAsync()).Should().Be(1);
    }

    [Theory]
    [InlineData(99, 1)]   // afiliado inexistente
    [InlineData(5, 1)]    // afiliado inactivo
    [InlineData(1, 99)]   // prestador inexistente
    [InlineData(1, 6)]    // prestador inactivo
    public async Task Rechaza_referencias_invalidas(int afiliadoId, int prestadorId)
    {
        await using var db = NuevoContexto();

        var act = () => CrearHandler(db).Handle(
            new CrearAutorizacionCommand("k1", Solicitud(afiliadoId, prestadorId)), default);

        await act.Should().ThrowAsync<ReferenciaInexistenteException>();
        (await db.Autorizaciones.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Actualizar_cambia_montos_y_servicios()
    {
        await using var db = NuevoContexto();
        var creada = await CrearHandler(db).Handle(new CrearAutorizacionCommand("k1", Solicitud()), default);

        var handler = new ActualizarAutorizacionHandler(db, new VerificadorReferencias(db), Politica);
        await handler.Handle(new ActualizarAutorizacionCommand(creada.Id, Solicitud(monto: 200m)), default);

        var a = await db.Autorizaciones.SingleAsync();
        a.MontoReclamado.Should().Be(200m);
        a.MontoArs.Should().Be(140m);
    }

    [Fact]
    public async Task Actualizar_una_inexistente_lanza_not_found()
    {
        await using var db = NuevoContexto();
        var handler = new ActualizarAutorizacionHandler(db, new VerificadorReferencias(db), Politica);

        var act = () => handler.Handle(new ActualizarAutorizacionCommand(Guid.NewGuid(), Solicitud()), default);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Inactivar_conserva_el_registro_y_publica_evento_una_sola_vez()
    {
        await using var db = NuevoContexto();
        var creada = await CrearHandler(db).Handle(new CrearAutorizacionCommand("k1", Solicitud()), default);
        var handler = new InactivarAutorizacionHandler(db);

        await handler.Handle(new InactivarAutorizacionCommand(creada.Id), default);
        await handler.Handle(new InactivarAutorizacionCommand(creada.Id), default);

        (await db.Autorizaciones.SingleAsync()).Estado.Should().Be(EstadoAutorizacion.Inactiva);
        (await db.Outbox.CountAsync(o => o.Tipo == "autorizacion.inactivada")).Should().Be(1);
    }

    [Fact]
    public async Task Listar_filtra_por_estado_y_pagina()
    {
        await using var db = NuevoContexto();
        var crear = CrearHandler(db);
        for (var i = 0; i < 5; i++)
            await crear.Handle(new CrearAutorizacionCommand($"k{i}", Solicitud(afiliadoId: i % 2 + 1)), default);
        var primera = await db.Autorizaciones.FirstAsync();
        await new InactivarAutorizacionHandler(db).Handle(new InactivarAutorizacionCommand(primera.Id), default);

        var handler = new ListarAutorizacionesHandler(db);
        var activas = await handler.Handle(new ListarAutorizacionesQuery { Estado = EstadoAutorizacion.Activa, TamanoPagina = 3 }, default);
        var deAfiliado1 = await handler.Handle(new ListarAutorizacionesQuery { AfiliadoId = 1 }, default);

        activas.Total.Should().Be(4);
        activas.Items.Should().HaveCount(3);
        deAfiliado1.Items.Should().OnlyContain(x => x.AfiliadoNombre == "Juan Pérez");
    }

    [Fact]
    public async Task Obtener_devuelve_el_detalle_con_nombres()
    {
        await using var db = NuevoContexto();
        MappingConfig.Registrar();
        var creada = await CrearHandler(db).Handle(new CrearAutorizacionCommand("k1", Solicitud()), default);

        var dto = await new ObtenerAutorizacionHandler(db).Handle(new ObtenerAutorizacionQuery(creada.Id), default);

        dto.AfiliadoNombre.Should().Be("Juan Pérez");
        dto.PrestadorNombre.Should().Be("Dr. Roberto Santos");
        dto.Servicios.Should().ContainSingle().Which.TipoServicioNombre.Should().Be("Consulta");
    }
}
