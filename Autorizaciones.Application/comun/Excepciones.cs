namespace Autorizaciones.Application.Comun;

public class NotFoundException(string mensaje) : Exception(mensaje);

public class ReferenciaInexistenteException(IReadOnlyList<string> faltantes)
    : Exception("Existen referencias a entidades inexistentes o inactivas.")
{
    public IReadOnlyList<string> Faltantes { get; } = faltantes;
}
