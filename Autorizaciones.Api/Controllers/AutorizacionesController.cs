using Autorizaciones.Application.Autorizaciones;
using Autorizaciones.Application.Autorizaciones.Comandos;
using Autorizaciones.Application.Autorizaciones.Consultas;
using Autorizaciones.Application.comun;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Autorizaciones.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AutorizacionesController(ISender mediator) : Controller
    {
        [HttpGet]
        public async Task<ActionResult<PaginaResultado<AutorizacionResumenDto>>> Listar([FromQuery] ListarAutorizacionesQuery query, CancellationToken ct)
            => Ok(await mediator.Send(query, ct));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AutorizacionDto>> Obtener(Guid id, CancellationToken ct)
            => Ok(await mediator.Send(new ObtenerAutorizacionQuery(id), ct));

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<AutorizacionDto>> Crear([FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            AutorizacionRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                return Problem("El header Idempotency-Key es obligatorio.", statusCode: StatusCodes.Status400BadRequest);
            }

            var resultado = await mediator.Send(new CrearAutorizacionCommand(idempotencyKey, request), ct);

            var dto = await mediator.Send(new ObtenerAutorizacionQuery(resultado.Id), ct);

            return resultado.Creada 
                ? CreatedAtAction(nameof(Obtener), new { id = resultado.Id }, dto) 
                : Ok(dto);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> Actualizar(Guid id, AutorizacionRequest request, CancellationToken ct)
        {
            await mediator.Send(new ActualizarAutorizacionCommand(id, request), ct);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> Inactivar(Guid id, CancellationToken ct)
        {
            await mediator.Send(new InactivarAutorizacionCommand(id), ct);
            return NoContent();
        }


    }
}
