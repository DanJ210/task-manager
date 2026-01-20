using TaskManager.Api.Repositories;
using TaskManager.Api.Models;
using System.Text.Json.Serialization;
using TaskStatus = TaskManager.Api.Models.TaskStatus;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
        policy.WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// In dev we serve HTTP to simplify proxying
app.UseCors("DevCors");

var tasks = app.MapGroup("/api/tasks");

// List with filters
tasks.MapGet("/", (string? status, string? q, DateOnly? dueFrom, DateOnly? dueTo, string? priority, ITaskRepository repo) =>
{
    return Results.Ok(repo.Filter(status, q, dueFrom, dueTo, priority));
});

// Get by id
tasks.MapGet("/{id}", (Guid id, ITaskRepository repo) =>
{
    var item = repo.Get(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

// Create
tasks.MapPost("/", (TaskCreateDto dto, ITaskRepository repo) =>
{
    var validationError = Validate(dto.Title, dto.Priority);
    if (validationError is not null) return Results.BadRequest(new { error = validationError });

    var item = new TaskItem
    {
        Id = Guid.NewGuid(),
        Title = dto.Title.Trim(),
        Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
        DueDate = dto.DueDate,
        Priority = NormalizePriority(dto.Priority),
        Status = TaskStatus.Todo,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    repo.Add(item);
    return Results.Created($"/api/tasks/{item.Id}", item);
});

// Update
tasks.MapPut("/{id}", (Guid id, TaskUpdateDto dto, ITaskRepository repo) =>
{
    var existing = repo.Get(id);
    if (existing is null) return Results.NotFound();

    var title = dto.Title ?? existing.Title;
    var priority = dto.Priority ?? existing.Priority;
    var validationError = Validate(title, priority);
    if (validationError is not null) return Results.BadRequest(new { error = validationError });

    existing.Title = title.Trim();
    existing.Description = dto.Description is null ? existing.Description : (string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim());
    existing.DueDate = dto.DueDate ?? existing.DueDate;
    existing.Priority = NormalizePriority(priority);
    existing.Status = dto.Status ?? existing.Status;
    existing.UpdatedAt = DateTime.UtcNow;

    repo.Update(existing);
    return Results.Ok(existing);
});

// Delete
tasks.MapDelete("/{id}", (Guid id, ITaskRepository repo) =>
{
    return repo.Remove(id) ? Results.NoContent() : Results.NotFound();
});

app.Run();

static string NormalizePriority(string priority)
{
    var p = priority.Trim().ToLowerInvariant();
    return p switch
    {
        "low" => "Low",
        "medium" => "Medium",
        "high" => "High",
        _ => "Medium"
    };
}

static string? Validate(string title, string priority)
{
    if (string.IsNullOrWhiteSpace(title)) return "Title is required.";
    if (title.Length > 200) return "Title must be <= 200 characters.";
    var p = priority.Trim().ToLowerInvariant();
    if (p is not ("low" or "medium" or "high")) return "Priority must be Low, Medium, or High.";
    return null;
}
