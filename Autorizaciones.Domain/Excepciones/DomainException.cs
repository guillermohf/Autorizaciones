namespace Autorizaciones.Domain.Excepciones;

/// <summary>Se lanza cuando se viola una regla de negocio.</summary>
public class DomainException(string mensaje) : Exception(mensaje);
