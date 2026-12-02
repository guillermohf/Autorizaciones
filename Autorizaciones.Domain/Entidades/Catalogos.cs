namespace Autorizaciones.Domain.Entidades;

public abstract class Catalogo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class TipoPrestador : Catalogo { }
public class TipoServicio : Catalogo { }
public class Intermediario : Catalogo { }
public class Contratante : Catalogo { }

public class Afiliado : Catalogo
{
    public string Documento { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}

public class Prestador : Catalogo
{
    public int TipoPrestadorId { get; set; }
    public TipoPrestador? TipoPrestador { get; set; }
    public bool Activo { get; set; } = true;
}
