namespace Practical_20.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebHostEnvironment _environment;

    public ExceptionMiddleware(
        RequestDelegate next,
        IWebHostEnvironment environment)
    {
        _next = next;
        _environment = environment;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ILoggingService loggingService)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await loggingService.LogExceptionAsync(exception);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var details = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title ="An unexpected error occurred.",
                Detail = _environment.IsDevelopment()
                        ? exception.ToString()
                        : "An unexpected error occurred."
            };

            await context.Response.WriteAsJsonAsync(details);
        }
    }
}