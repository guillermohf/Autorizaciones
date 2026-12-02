namespace Autorizaciones.Domain.Servicios;

public readonly record struct Distribucion(decimal MontoArs, decimal MontoAfiliado);

/// <summary>
/// Define como se reparte un monto reclamado entre la ARS y el afiliado.
/// Para cambiar la regla basta con otra implementacion registrada en DI.
/// </summary>
public interface IPoliticaDistribucion
{
    Distribucion Calcular(decimal montoReclamado);
}
