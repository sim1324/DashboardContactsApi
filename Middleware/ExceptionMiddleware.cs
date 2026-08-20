using Npgsql;

namespace DashboardContactsApi.Middleware;

public class ExceptionMiddleware(RequestDelegate next,ILogger<ExceptionMiddleware> logger)
{
    private readonly RequestDelegate _next=next;
    private readonly ILogger<ExceptionMiddleware> _logger=logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");

            var statusCode = 500;
            var message = "An unexpected error occurred.";

            if (ex is NpgsqlException || ex is PostgresException)
            {
                statusCode = 503;
                message = "Database server error. Please try again later.";
            }
            else
            {
                statusCode = ex switch
                {
                    KeyNotFoundException => 404,
                    ArgumentException => 400,
                    InvalidOperationException => 409,
                    _ => 500
                };

                if (statusCode != 500)
                {
                    message = ex.Message;
                }
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                status = statusCode,
                message
            });
        }
    }
}