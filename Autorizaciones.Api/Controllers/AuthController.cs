using System.Security.Claims;
using Autorizaciones.Api.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Autorizaciones.Api.Controllers
{
    
    public record TokenRequest(string Usuario, string Clave);
    public record TokenResponse(string AccesToken, int ExpiraEnSegundos);

    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController(IOptions<JwtOptions> options) : ControllerBase
    {
        [HttpPost("token")]
        public ActionResult<TokenResponse> Token(TokenRequest request)
        {
            var jwt = options.Value;
            var usuario = jwt.Usuarios.FirstOrDefault(x => x.Usuario == request.Usuario && x.Clave == request.Clave);

            if(usuario is null)
            {
                return Unauthorized();
            }

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = DateTime.UtcNow.AddMinutes(jwt.Minutos),
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, usuario.Usuario),
                    new Claim(ClaimTypes.Name, usuario.Usuario),
                    new Claim(ClaimTypes.Role, usuario.Rol)
                }),

                SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)), SecurityAlgorithms.HmacSha256)
            };
            var token = new JsonWebTokenHandler().CreateToken(descriptor);
            return new TokenResponse(token, jwt.Minutos * 60);

        }




    }
}
