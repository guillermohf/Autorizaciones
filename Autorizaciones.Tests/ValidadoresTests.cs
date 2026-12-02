using Autorizaciones.Application.Autorizaciones;
using Autorizaciones.Application.Autorizaciones.Consultas;
using FluentAssertions;
using Xunit;

namespace Autorizaciones.Tests;

public class ValidadoresTests
{
    private static AutorizacionRequest Valido(params ServicioRequest[] servicios) =>
        new(1, 1, 1, 1, new DateOnly(2026, 1, 10), null, servicios.ToList());

    private readonly AutorizacionRequestValidator _validator = new();

    [Fact]
    public void Acepta_una_solicitud_valida()
    {
        _validator.Validate(Valido(new ServicioRequest(1, "Consulta", 1500.50m))).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Rechaza_sin_servicios()
    {
        _validator.Validate(Valido()).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Rechaza_montos_no_positivos(double monto)
    {
        _validator.Validate(Valido(new ServicioRequest(1, null, (decimal)monto))).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Rechaza_mas_de_dos_decimales()
    {
        _validator.Validate(Valido(new ServicioRequest(1, null, 10.123m))).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Listado_rechaza_rango_de_fechas_invertido()
    {
        var q = new ListarAutorizacionesQuery { Desde = new DateOnly(2026, 5, 1), Hasta = new DateOnly(2026, 1, 1) };
        new ListarAutorizacionesValidator().Validate(q).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Listado_limita_el_tamano_de_pagina()
    {
        var q = new ListarAutorizacionesQuery { TamanoPagina = 1000 };
        new ListarAutorizacionesValidator().Validate(q).IsValid.Should().BeFalse();
    }
}
