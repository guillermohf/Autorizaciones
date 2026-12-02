namespace Autorizaciones.Api.Seguridad;

public class UsuarioDemo
{
    public string Usuario { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}

public class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int Minutos { get; set; } = 60;
    public List<UsuarioDemo> Usuarios { get; set; } = [];
}
