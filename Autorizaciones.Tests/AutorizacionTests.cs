using Autorizaciones.Domain.Entidades;
using Autorizaciones.Domain.Excepciones;
using Autorizaciones.Domain.Servicios;
using FluentAssertions;
using Xunit;

namespace Autorizaciones.Tests;

public class AutorizacionTests
{
    private static readonly IPoliticaDistribucion Politica = new PoliticaDistribucionPorcentual();

    private static Autorizacion Nueva(params ItemServicio[] items) =>
        Autorizacion.Crear("key-1", 1, 1, 1, 1, new DateOnly(2026, 1, 15), null, items, Politica);

    [Fact]
    public void Calcula_totales_a_partir_de_los_servicios()
    {
        var a = Nueva(new ItemServicio(1, null, 1000m), new ItemServicio(4, null, 500m));

        a.MontoReclamado.Should().Be(1500m);
        a.MontoArs.Should().Be(1050m);
        a.MontoAfiliado.Should().Be(450m);
        a.Detalles.Should().HaveCount(2);
        a.Estado.Should().Be(EstadoAutorizacion.Activa);
    }

    [Fact]
    public void Exige_al_menos_un_servicio()
    {
        var act = () => Nueva();
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void No_acepta_montos_en_cero_o_negativos()
    {
        var act = () => Nueva(new ItemServicio(1, null, -5m));
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Actualizar_reemplaza_los_servicios_y_recalcula()
    {
        var a = Nueva(new ItemServicio(1, null, 1000m));

        a.Actualizar(2, 1, 1, 1, new DateOnly(2026, 2, 1), "nota", [new ItemServicio(5, null, 200m)], Politica);

        a.AfiliadoId.Should().Be(2);
        a.Detalles.Should().ContainSingle();
        a.MontoReclamado.Should().Be(200m);
        a.FechaActualizacion.Should().NotBeNull();
    }

    [Fact]
    public void Inactivar_es_idempotente_y_bloquea_modificaciones()
    {
        var a = Nueva(new ItemServicio(1, null, 100m));

        a.Inactivar().Should().BeTrue();
        a.Inactivar().Should().BeFalse();

        var act = () => a.Actualizar(1, 1, 1, 1, new DateOnly(2026, 1, 1), null, [new ItemServicio(1, null, 10m)], Politica);
        act.Should().Throw<DomainException>();
    }
}
