using System.Diagnostics;

namespace StudyTasksApi.Middleware;

public class TimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TimingMiddleware> _logger;

    public TimingMiddleware(RequestDelegate next, ILogger<TimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var watch = Stopwatch.StartNew();

        await _next(context);

        watch.Stop();

        var requestId = context.Items["RequestId"]?.ToString();

        _logger.LogInformation(
            "Request {RequestId} executed in {Time} ms",
            requestId,
            watch.ElapsedMilliseconds
        );
    }
}
