using System.Text.Json;
using LabReservation.Infrastructure.Exceptions;

namespace LabReservation.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await ManejarExcepcionAsync(context, ex);
        }
    }

    private async Task ManejarExcepcionAsync(HttpContext context, Exception ex)
    {
        var (statusCode, mensaje) = ex switch
        {
            ReservaSolapadaException => (StatusCodes.Status409Conflict, ex.Message),

            ComputadoraNotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            EstudianteNotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            LaboratorioNotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            ReservaNotFoundException => (StatusCodes.Status404NotFound, ex.Message),

            ComputadoraException => (StatusCodes.Status400BadRequest, ex.Message),
            EstudianteException => (StatusCodes.Status400BadRequest, ex.Message),
            LaboratorioException => (StatusCodes.Status400BadRequest, ex.Message),
            ReservaException => (StatusCodes.Status400BadRequest, ex.Message),

            _ => (StatusCodes.Status500InternalServerError, "Ocurrio un error interno en el servidor.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(ex, "Error no controlado procesando {Metodo} {Ruta}",
                context.Request.Method, context.Request.Path);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var respuesta = new
        {
            estado = statusCode,
            mensaje
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(respuesta));
    }
}
