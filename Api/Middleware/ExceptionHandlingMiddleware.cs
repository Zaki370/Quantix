using Application.Common.Exceptions;
using Domain.Enums;

namespace Api.Middleware;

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
        catch (UnauthorizedException ex)
        {
            _logger.LogWarning(ex, "Unauthorized exception: {ErrorCode} - {Message}", ex.ErrorCode, ex.Message);

            await WriteErrorResponse(
                context,
                StatusCodes.Status401Unauthorized,
                ex.ErrorCode,
                ex.Message
            );

            return;
        }
        catch (BaseException ex)
        {
            _logger.LogWarning(ex, "Base exception: {ErrorCode} - {Message}", ex.ErrorCode, ex.Message);

            await WriteErrorResponse(
                context,
                StatusCodes.Status400BadRequest,
                ex.ErrorCode,
                ex.Message
            );

            return;
        }        
        catch (Exception ex)
        {
            // TaskCanceledException often originates from cancelled requests or DB timeouts
            // surfaced by Npgsql. Return 503 ServiceUnavailable to indicate temporary issue.
            if (ex is TaskCanceledException || ex.InnerException is TaskCanceledException)
            {
                _logger.LogWarning(ex, "Request cancelled or timeout occurred");

                await WriteErrorResponse(
                    context,
                    StatusCodes.Status503ServiceUnavailable,
                    ErrorCode.TIMEOUT,
                    "Die Anfrage wurde abgebrochen oder das Backend ist derzeit nicht erreichbar."
                );

                return;
            }

            _logger.LogError(ex, "Unhandled exception");

            await WriteErrorResponse(
                context,
                StatusCodes.Status500InternalServerError,
                ErrorCode.INTERNAL_ERROR,
                "Ein interner Fehler ist aufgetreten."
            );

            return;
        }
    }

    private static async Task WriteErrorResponse(
        HttpContext context,
        int statusCode,
        ErrorCode errorCode,
        string message,
        object? details = null)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var error = new
        {
            status = statusCode,
            errorCode = (int)errorCode,
            message,
            details
        };

        await context.Response.WriteAsJsonAsync(error);
    }
}
