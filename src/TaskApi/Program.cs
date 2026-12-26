using TaskApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ITaskStore, InMemoryTaskStore>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", utc = DateTime.UtcNow }));

app.MapGet("/api/tasks", (ITaskStore store) => Results.Ok(store.GetAll()));

app.MapGet("/api/tasks/{id:int}", (int id, ITaskStore store) =>
    store.GetById(id) is { } task ? Results.Ok(task) : Results.NotFound());

app.MapPost("/api/tasks", (CreateTaskRequest request, ITaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
        return Results.BadRequest(new { error = "Title is required." });

    var task = store.Add(request.Title.Trim());
    return Results.Created($"/api/tasks/{task.Id}", task);
});

app.MapPut("/api/tasks/{id:int}/complete", (int id, ITaskStore store) =>
    store.Complete(id) is { } task ? Results.Ok(task) : Results.NotFound());

app.MapDelete("/api/tasks/{id:int}", (int id, ITaskStore store) =>
    store.Remove(id) ? Results.NoContent() : Results.NotFound());

app.Run();

// Exposed so the test project can use WebApplicationFactory<Program>.
public partial class Program { }
