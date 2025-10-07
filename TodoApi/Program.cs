using System.Diagnostics;
using System.Diagnostics.Metrics;
using Npgsql;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using TodoApi.Data;
using TodoApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure ActivitySource and Meter for OpenTelemetry
const string serviceName = "TodoApi";
const string serviceVersion = "1.0.0";

var activitySource = new ActivitySource(serviceName, serviceVersion);
var meter = new Meter(serviceName, serviceVersion);

// Custom metrics
var todoCreatedCounter = meter.CreateCounter<long>("todo.created", "items", "Number of todos created");
var todoCompletedCounter = meter.CreateCounter<long>("todo.completed", "items", "Number of todos completed");
var todoDeletedCounter = meter.CreateCounter<long>("todo.deleted", "items", "Number of todos deleted");
var activeTodosGauge = meter.CreateObservableGauge("todo.active", () => GetActiveTodoCount(builder.Configuration), "items", "Number of active todos");

// Configure OpenTelemetry - All telemetry goes through OTel Collector
var otlpEndpoint = builder.Configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317";

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(serviceName, serviceVersion: serviceVersion)
        .AddAttributes(new Dictionary<string, object>
        {
            ["deployment.environment"] = builder.Environment.EnvironmentName,
            ["host.name"] = Environment.MachineName
        }))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter(serviceName)
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(otlpEndpoint);
        })
        .AddConsoleExporter())
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options =>
        {
            options.RecordException = true;
            options.EnrichWithHttpRequest = (activity, httpRequest) =>
            {
                activity.SetTag("http.request.content_length", httpRequest.ContentLength);
            };
        })
        .AddHttpClientInstrumentation()
        .AddSource(serviceName)
        .AddNpgsql()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(otlpEndpoint);
        })
        .AddConsoleExporter());

// Register services
builder.Services.AddSingleton(activitySource);
builder.Services.AddSingleton(meter);
builder.Services.AddSingleton(todoCreatedCounter);
builder.Services.AddSingleton(todoCompletedCounter);
builder.Services.AddSingleton(todoDeletedCounter);
builder.Services.AddScoped<TodoRepository>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// Minimal API endpoints
app.MapGet("/", () => new
{
    service = serviceName,
    version = serviceVersion,
    status = "healthy",
    timestamp = DateTime.UtcNow
}).WithName("Root").WithOpenApi();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    timestamp = DateTime.UtcNow
})).WithName("HealthCheck").WithOpenApi();

app.MapGet("/api/todos", async (TodoRepository repo) =>
{
    using var activity = activitySource.StartActivity("GET /api/todos");
    var todos = await repo.GetAllAsync();
    return Results.Ok(todos);
}).WithName("GetAllTodos").WithOpenApi();

app.MapGet("/api/todos/{id:int}", async (int id, TodoRepository repo) =>
{
    using var activity = activitySource.StartActivity("GET /api/todos/{id}");
    activity?.SetTag("todo.id", id);

    var todo = await repo.GetByIdAsync(id);
    if (todo == null)
    {
        activity?.SetTag("http.status_code", 404);
        return Results.NotFound(new { message = $"Todo with id {id} not found" });
    }

    return Results.Ok(todo);
}).WithName("GetTodoById").WithOpenApi();

app.MapPost("/api/todos", async (CreateTodoRequest request, TodoRepository repo, Counter<long> createdCounter) =>
{
    using var activity = activitySource.StartActivity("POST /api/todos");

    if (string.IsNullOrWhiteSpace(request.Title))
    {
        activity?.SetTag("http.status_code", 400);
        return Results.BadRequest(new { message = "Title is required" });
    }

    var todo = await repo.CreateAsync(request);
    createdCounter.Add(1, new KeyValuePair<string, object?>("todo.title", request.Title));

    activity?.SetTag("http.status_code", 201);
    return Results.Created($"/api/todos/{todo.Id}", todo);
}).WithName("CreateTodo").WithOpenApi();

app.MapPut("/api/todos/{id:int}", async (int id, UpdateTodoRequest request, TodoRepository repo, Counter<long> completedCounter) =>
{
    using var activity = activitySource.StartActivity("PUT /api/todos/{id}");
    activity?.SetTag("todo.id", id);

    var existingTodo = await repo.GetByIdAsync(id);
    if (existingTodo == null)
    {
        activity?.SetTag("http.status_code", 404);
        return Results.NotFound(new { message = $"Todo with id {id} not found" });
    }

    var wasCompleted = existingTodo.IsCompleted;
    var todo = await repo.UpdateAsync(id, request);

    if (todo != null && !wasCompleted && todo.IsCompleted)
    {
        completedCounter.Add(1, new KeyValuePair<string, object?>("todo.id", id));
    }

    return Results.Ok(todo);
}).WithName("UpdateTodo").WithOpenApi();

app.MapDelete("/api/todos/{id:int}", async (int id, TodoRepository repo, Counter<long> deletedCounter) =>
{
    using var activity = activitySource.StartActivity("DELETE /api/todos/{id}");
    activity?.SetTag("todo.id", id);

    var deleted = await repo.DeleteAsync(id);
    if (!deleted)
    {
        activity?.SetTag("http.status_code", 404);
        return Results.NotFound(new { message = $"Todo with id {id} not found" });
    }

    deletedCounter.Add(1, new KeyValuePair<string, object?>("todo.id", id));
    return Results.NoContent();
}).WithName("DeleteTodo").WithOpenApi();

app.Run();

// Helper function for active todo gauge
static int GetActiveTodoCount(IConfiguration configuration)
{
    try
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(connectionString)) return 0;

        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        using var command = new Npgsql.NpgsqlCommand("SELECT COUNT(*) FROM todos WHERE is_completed = false", connection);
        return Convert.ToInt32(command.ExecuteScalar());
    }
    catch
    {
        return 0;
    }
}

