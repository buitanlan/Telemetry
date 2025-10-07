using System.Diagnostics;
using Npgsql;
using TodoApi.Models;

namespace TodoApi.Data;

public class TodoRepository : IDisposable
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly ActivitySource _activitySource;

    public TodoRepository(IConfiguration configuration, ActivitySource activitySource)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        // Create NpgsqlDataSource with OpenTelemetry support (automatic with Npgsql.OpenTelemetry package)
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        _dataSource = dataSourceBuilder.Build();
        _activitySource = activitySource;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        using var activity = _activitySource.StartActivity("GetAllTodos", ActivityKind.Internal);

        var todos = new List<TodoItem>();

        await using var connection = await _dataSource.OpenConnectionAsync();

        using var command = new NpgsqlCommand(
            "SELECT id, title, description, is_completed, created_at, completed_at FROM todos ORDER BY created_at DESC",
            connection);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            todos.Add(MapToTodoItem(reader));
        }

        activity?.SetTag("todo.count", todos.Count);
        return todos;
    }

    public async Task<TodoItem?> GetByIdAsync(int id)
    {
        using var activity = _activitySource.StartActivity("GetTodoById", ActivityKind.Internal);
        activity?.SetTag("todo.id", id);

        await using var connection = await _dataSource.OpenConnectionAsync();

        using var command = new NpgsqlCommand(
            "SELECT id, title, description, is_completed, created_at, completed_at FROM todos WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            activity?.SetTag("todo.found", true);
            return MapToTodoItem(reader);
        }

        activity?.SetTag("todo.found", false);
        return null;
    }

    public async Task<TodoItem> CreateAsync(CreateTodoRequest request)
    {
        using var activity = _activitySource.StartActivity("CreateTodo", ActivityKind.Internal);
        activity?.SetTag("todo.title", request.Title);

        await using var connection = await _dataSource.OpenConnectionAsync();

        using var command = new NpgsqlCommand(
            @"INSERT INTO todos (title, description, is_completed, created_at) 
              VALUES (@title, @description, @isCompleted, @createdAt) 
              RETURNING id, title, description, is_completed, created_at, completed_at",
            connection);

        command.Parameters.AddWithValue("title", request.Title);
        command.Parameters.AddWithValue("description", (object?)request.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("isCompleted", false);
        command.Parameters.AddWithValue("createdAt", DateTime.UtcNow);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

        var todo = MapToTodoItem(reader);
        activity?.SetTag("todo.id", todo.Id);
        return todo;
    }

    public async Task<TodoItem?> UpdateAsync(int id, UpdateTodoRequest request)
    {
        using var activity = _activitySource.StartActivity("UpdateTodo", ActivityKind.Internal);
        activity?.SetTag("todo.id", id);

        var existing = await GetByIdAsync(id);
        if (existing == null)
        {
            activity?.SetTag("todo.found", false);
            return null;
        }

        await using var connection = await _dataSource.OpenConnectionAsync();

        var title = request.Title ?? existing.Title;
        var description = request.Description ?? existing.Description;
        var isCompleted = request.IsCompleted ?? existing.IsCompleted;
        var completedAt = isCompleted && !existing.IsCompleted ? DateTime.UtcNow : existing.CompletedAt;

        using var command = new NpgsqlCommand(
            @"UPDATE todos 
              SET title = @title, description = @description, is_completed = @isCompleted, completed_at = @completedAt
              WHERE id = @id
              RETURNING id, title, description, is_completed, created_at, completed_at",
            connection);

        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("title", title);
        command.Parameters.AddWithValue("description", (object?)description ?? DBNull.Value);
        command.Parameters.AddWithValue("isCompleted", isCompleted);
        command.Parameters.AddWithValue("completedAt", (object?)completedAt ?? DBNull.Value);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

        activity?.SetTag("todo.updated", true);
        return MapToTodoItem(reader);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var activity = _activitySource.StartActivity("DeleteTodo", ActivityKind.Internal);
        activity?.SetTag("todo.id", id);

        await using var connection = await _dataSource.OpenConnectionAsync();

        using var command = new NpgsqlCommand("DELETE FROM todos WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        var deleted = rowsAffected > 0;

        activity?.SetTag("todo.deleted", deleted);
        return deleted;
    }

    private static TodoItem MapToTodoItem(NpgsqlDataReader reader)
    {
        return new TodoItem
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
            IsCompleted = reader.GetBoolean(3),
            CreatedAt = reader.GetDateTime(4),
            CompletedAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
        };
    }

    public void Dispose()
    {
        _dataSource.Dispose();
    }
}

