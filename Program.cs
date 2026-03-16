using StudyTasksApi.DTO;
using StudyTasksApi.Models;
using StudyTasksApi.Services;
using StudyTasksApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TaskRepository>();

var app = builder.Build();

app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<TimingMiddleware>();


app.MapGet("/api/items", (TaskRepository repo) =>
{
    return Results.Ok(repo.GetAll());
});


app.MapGet("/api/items/{id}", (int id, TaskRepository repo, HttpContext context) =>
{
    var task = repo.GetById(id);

    if (task == null)
    {
        var requestId = context.Items["RequestId"]?.ToString();

        return Results.NotFound(new
        {
            code = "not_found",
            message = "Task not found",
            requestId = requestId
        });
    }

    return Results.Ok(task);
});


app.MapPost("/api/items", (CreateTaskRequest request, TaskRepository repo, HttpContext context) =>
{
    var requestId = context.Items["RequestId"]?.ToString();

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new
        {
            code = "validation_error",
            message = "Name cannot be empty",
            requestId = requestId
        });
    }

    if (request.Difficulty < 0)
    {
        return Results.BadRequest(new
        {
            code = "validation_error",
            message = "Difficulty cannot be negative",
            requestId = requestId
        });
    }

    var task = new StudyTask
    {
        Name = request.Name,
        Difficulty = request.Difficulty,
        Subject = request.Subject
    };

    repo.Add(task);

    return Results.Created($"/api/items/{task.Id}", task);
});


app.Run();
