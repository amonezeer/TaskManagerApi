using System.Net;
using System.Text.Json;

namespace TaskManagerApi.Middleware;

// глобальный обработчик, сделал для того чтобы не писать try/catch везде
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _log;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Необработанное исключение: {Message}", ex.Message);
            await WriteErrorResponse(ctx, ex);
        }
    }

    private static async Task WriteErrorResponse(HttpContext ctx, Exception ex)
    {
        ctx.Response.ContentType = "application/json";

        var (statusCode, message) = ex switch
        {
            ArgumentException => (HttpStatusCode.BadRequest, ex.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Нет доступа"),
            _ => (HttpStatusCode.InternalServerError, "Внутренняя ошибка сервера")
        };

        ctx.Response.StatusCode = (int)statusCode;

        var body = JsonSerializer.Serialize(new { error = message });
        await ctx.Response.WriteAsync(body);
    }
}
