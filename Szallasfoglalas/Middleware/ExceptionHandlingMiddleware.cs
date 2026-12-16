using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Szallasfoglalas.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger
)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Nem kezelt API-hiba");
            var status = ex switch
            {
                KeyNotFoundException => StatusCodes.Status404NotFound,
                ArgumentException => StatusCodes.Status400BadRequest,
                InvalidOperationException => StatusCodes.Status409Conflict,
                DbUpdateException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError,
            };
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(
                new ProblemDetails
                {
                    Status = status,
                    Title = status == 500 ? "Belső szerverhiba" : "A kérés nem hajtható végre",
                    Detail =
                        status == 500
                            ? "Váratlan hiba történt."
                            : ex.InnerException?.Message ?? ex.Message,
                }
            );
        }
    }
}
