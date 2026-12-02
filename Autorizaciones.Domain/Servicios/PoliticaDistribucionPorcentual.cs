using Autorizaciones.Domain.Excepciones;

namespace Autorizaciones.Domain.Servicios;

public class PoliticaDistribucionPorcentual : IPoliticaDistribucion
{
    private readonly decimal _porcentajeArs;

    public PoliticaDistribucionPorcentual(decimal porcentajeArs = 0.70m)
    {
        if (porcentajeArs is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(porcentajeArs), "Debe estar entre 0 y 1.");
        _porcentajeArs = porcentajeArs;
    }

    public Distribucion Calcular(decimal montoReclamado)
    {
        if (montoReclamado < 0)
            throw new DomainException("El monto reclamado no puede ser negativo.");

        var ars = Math.Round(montoReclamado * _porcentajeArs, 2, MidpointRounding.AwayFromZero);
        // El afiliado absorbe el redondeo para que ars + afiliado == reclamado siempre.
        return new Distribucion(ars, montoReclamado - ars);
    }
}
