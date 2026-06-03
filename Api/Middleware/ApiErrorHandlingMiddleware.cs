using Api.Common.Responses;
using Application.Common.Exceptions;
using Domain.Enums;

namespace Api.Middleware;

public class ApiErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiErrorHandlingMiddleware> _logger;

    public ApiErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ApiErrorHandlingMiddleware> logger)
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
            _logger.LogWarning(ex, "Unauthorized: {Code}", ex.ErrorCode);

            await WriteError(
                context,
                StatusCodes.Status401Unauthorized,
                ex.ErrorCode.ToString(),
                ex.Message
            );
        }
        catch (BaseException ex)
        {
            _logger.LogWarning(ex, "Base exception: {Code}", ex.ErrorCode);

            await WriteError(
                context,
                StatusCodes.Status400BadRequest,
                ex.ErrorCode.ToString(),
                ex.Message
            );
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Timeout / cancelled request");

            await WriteError(
                context,
                StatusCodes.Status503ServiceUnavailable,
                ErrorCode.TIMEOUT.ToString(),
                "Die Anfrage wurde abgebrochen oder ist abgelaufen."
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");

            await WriteError(
                context,
                StatusCodes.Status500InternalServerError,
                ErrorCode.INTERNAL_ERROR.ToString(),
                "Ein interner Fehler ist aufgetreten."
            );
        }
    }

    private static async Task WriteError(
        HttpContext context,
        int statusCode,
        string code,
        string message,
        string? details = null)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new ApiResponse<object>
        {
            Success = false,
            Error = new ApiError
            {
                StatusCode = statusCode,
                Code = code,
                Message = message,
                Details = details ?? string.Empty
            },
            Meta = new Meta
            {
                Timestamp = DateTime.UtcNow
            }
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}