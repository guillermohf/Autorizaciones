using Autorizaciones.Domain.Excepciones;
using Autorizaciones.Domain.Servicios;
using FluentAssertions;
using Xunit;

namespace Autorizaciones.Tests;

public class PoliticaDistribucionTests
{
    [Fact]
    public void Reparte_70_30_por_defecto()
    {
        var r = new PoliticaDistribucionPorcentual().Calcular(1000m);
        r.MontoArs.Should().Be(700m);
        r.MontoAfiliado.Should().Be(300m);
    }

    [Theory]
    [InlineData(100.01)]
    [InlineData(0.01)]
    [InlineData(333.33)]
    public void La_suma_siempre_es_igual_al_monto_reclamado(double monto)
    {
        var m = (decimal)monto;
        var r = new PoliticaDistribucionPorcentual().Calcular(m);
        (r.MontoArs + r.MontoAfiliado).Should().Be(m);
    }

    [Fact]
    public void Permite_cambiar_el_porcentaje()
    {
        var r = new PoliticaDistribucionPorcentual(0.80m).Calcular(100m);
        r.MontoArs.Should().Be(80m);
        r.MontoAfiliado.Should().Be(20m);
    }

    [Fact]
    public void Rechaza_montos_negativos()
    {
        var act = () => new PoliticaDistribucionPorcentual().Calcular(-1m);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Rechaza_porcentaje_invalido()
    {
        var act = () => new PoliticaDistribucionPorcentual(1.5m);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
