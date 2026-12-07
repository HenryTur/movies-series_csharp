using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Exceptions;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title, detail) = exception switch
        {
            ConflictException e           => (StatusCodes.Status409Conflict, "Ristiriita", e.Message),
            InvalidCredentialsException e => (StatusCodes.Status401Unauthorized, "Tunnistautuminen epäonnistui", e.Message),
            NotFoundException e           => (StatusCodes.Status404NotFound, "Ei löytynyt", e.Message),
            ForbiddenException e          => (StatusCodes.Status403Forbidden, "Ei oikeutta", e.Message),
            BusinessRuleException e       => (StatusCodes.Status422UnprocessableEntity, "Sääntö estää toiminnon", e.Message),
            _                             => (StatusCodes.Status500InternalServerError, "Palvelinvirhe", "Tapahtui odottamaton virhe.")
        };

        if (status >= 500)
            logger.LogError(exception, "Käsittelemätön virhe: {Path}", context.Request.Path);
        else
            logger.LogWarning("{Type}: {Message}", exception.GetType().Name, exception.Message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", ct);
        return true;
    }
}