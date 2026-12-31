namespace TestApi.Todos;

public sealed record Todo(Guid Id, string Title, bool IsDone, DateTimeOffset CreatedAt);

public sealed record CreateTodoRequest(string? Title);

public sealed record UpdateTodoRequest(string? Title, bool IsDone);
