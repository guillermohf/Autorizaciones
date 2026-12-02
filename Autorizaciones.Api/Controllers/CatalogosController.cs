using Autorizaciones.Application.Catalogos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Autorizaciones.Api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    [Authorize]
    public class CatalogosController(ISender mediator) : Controller
    {

        [HttpGet("{tipo}")]
        public async Task<ActionResult<IReadOnlyList<CatalogoItemDto>>> Listar(TipoCatalogo tipo, CancellationToken ct)
            => Ok(await mediator.Send(new ListarCatalogoQuery(tipo), ct));
    }
}
