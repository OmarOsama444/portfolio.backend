using Domain.Abstractions;

namespace Api.Middleware;

public class ExceptionLocalizationMiddleware(RequestDelegate next, ILogger<ExceptionLocalizationMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (LocalizedHttpException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsJsonAsync(new
            {
                code = ex.ErrorCode,
                status = ex.StatusCode,
                message = $"{ex.ErrorCode}_{ex.StatusCode} {string.Join(", ", ex.MessageArgs)}".TrimEnd()
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { code = "INTERNAL_ERROR", status = 500, message = "INTERNAL_ERROR_500" });
        }
    }
}
