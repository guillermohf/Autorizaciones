using System.Diagnostics;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Autorizaciones.Application.Comun;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (validators.Any())
        {
            var contexto = new ValidationContext<TRequest>(request);
            var resultados = await Task.WhenAll(validators.Select(v => v.ValidateAsync(contexto, ct)));
            var errores = resultados.SelectMany(r => r.Errors).Where(e => e is not null).ToList();
            if (errores.Count > 0) throw new ValidationException(errores);
        }
        return await next();
    }
}

public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var nombre = typeof(TRequest).Name;
        var reloj = Stopwatch.StartNew();
        var respuesta = await next();
        reloj.Stop();

        if (reloj.ElapsedMilliseconds > 500)
            logger.LogWarning("Request lento {Request}: {Ms} ms", nombre, reloj.ElapsedMilliseconds);
        else
            logger.LogInformation("Request {Request} procesado en {Ms} ms", nombre, reloj.ElapsedMilliseconds);

        return respuesta;
    }
}
