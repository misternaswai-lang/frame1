using System.Text.Json;

namespace StudyTasksApi.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var requestId = context.Items["RequestId"]?.ToString();

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var error = new
            {
                code = "server_error",
                message = ex.Message,
                requestId = requestId
            };

            var json = JsonSerializer.Serialize(error);
            await context.Response.WriteAsync(json);
        }
    }
}
