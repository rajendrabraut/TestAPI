using System.Collections.Concurrent;

namespace TestApi.Todos;

/// <summary>
/// In-memory store for trying API patterns without a database.
/// Swap it for an EF Core or Dapper repository when the API needs real persistence.
/// </summary>
public sealed class TodoStore(TimeProvider clock)
{
    private readonly ConcurrentDictionary<Guid, Todo> _todos = new();

    public IReadOnlyList<Todo> List() =>
        _todos.Values.OrderBy(t => t.CreatedAt).ToList();

    public Todo? Find(Guid id) =>
        _todos.TryGetValue(id, out var todo) ? todo : null;

    public Todo Add(string title)
    {
        var todo = new Todo(Guid.NewGuid(), title, false, clock.GetUtcNow());
        _todos[todo.Id] = todo;
        return todo;
    }

    public Todo? Update(Guid id, string title, bool isDone)
    {
        while (_todos.TryGetValue(id, out var current))
        {
            var updated = current with { Title = title, IsDone = isDone };
            if (_todos.TryUpdate(id, updated, current))
                return updated;
        }

        return null;
    }

    public bool Remove(Guid id) => _todos.TryRemove(id, out _);
}
