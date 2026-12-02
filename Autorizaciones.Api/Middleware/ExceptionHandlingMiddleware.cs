using Autorizaciones.Application.Comun;
using Autorizaciones.Domain.Excepciones;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Api.Middleware;

/// <summary>Convierte excepciones en respuestas ProblemDetails consistentes.</summary>
public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await ManejarAsync(context, ex);
        }
    }

    private async Task ManejarAsync(HttpContext context, Exception ex)
    {
        var problema = new ProblemDetails { Instance = context.Request.Path };
        problema.Extensions["traceId"] = context.TraceIdentifier;

        switch (ex)
        {
            case ValidationException v:
                problema.Status = StatusCodes.Status400BadRequest;
                problema.Title = "Errores de validación";
                problema.Extensions["errores"] = v.Errors
                    .GroupBy(e => e.PropertyName.Replace("Datos.", ""))
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());
                break;
            case NotFoundException n:
                problema.Status = StatusCodes.Status404NotFound;
                problema.Title = "Recurso no encontrado";
                problema.Detail = n.Message;
                break;
            case ReferenciaInexistenteException r:
                problema.Status = StatusCodes.Status422UnprocessableEntity;
                problema.Title = r.Message;
                problema.Extensions["referencias"] = r.Faltantes;
                break;
            case DomainException d:
                problema.Status = StatusCodes.Status422UnprocessableEntity;
                problema.Title = "Regla de negocio incumplida";
                problema.Detail = d.Message;
                break;
            case DbUpdateConcurrencyException:
                problema.Status = StatusCodes.Status409Conflict;
                problema.Title = "Conflicto de concurrencia";
                problema.Detail = "El recurso fue modificado por otra solicitud. Consulte de nuevo e intente otra vez.";
                break;
            default:
                logger.LogError(ex, "Error no controlado en {Path}", context.Request.Path);
                problema.Status = StatusCodes.Status500InternalServerError;
                problema.Title = "Error interno del servidor";
                break;
        }

        context.Response.StatusCode = problema.Status!.Value;
        await context.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
    }
}
