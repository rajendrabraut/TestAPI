using Microsoft.AspNetCore.Http.HttpResults;

namespace TestApi.Todos;

public static class TodoEndpoints
{
    private const int MaxTitleLength = 200;

    public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/todos").WithTags("Todos");

        group.MapGet("/", (TodoStore store) => TypedResults.Ok(store.List()));

        group.MapGet("/{id:guid}", Results<Ok<Todo>, NotFound> (Guid id, TodoStore store) =>
            store.Find(id) is { } todo ? TypedResults.Ok(todo) : TypedResults.NotFound());

        group.MapPost("/", Results<Created<Todo>, ValidationProblem> (CreateTodoRequest request, TodoStore store) =>
        {
            if (Validate(request.Title) is { } errors)
                return TypedResults.ValidationProblem(errors);

            var todo = store.Add(request.Title!.Trim());
            return TypedResults.Created($"/api/todos/{todo.Id}", todo);
        });

        group.MapPut("/{id:guid}", Results<Ok<Todo>, NotFound, ValidationProblem> (Guid id, UpdateTodoRequest request, TodoStore store) =>
        {
            if (Validate(request.Title) is { } errors)
                return TypedResults.ValidationProblem(errors);

            return store.Update(id, request.Title!.Trim(), request.IsDone) is { } todo
                ? TypedResults.Ok(todo)
                : TypedResults.NotFound();
        });

        group.MapDelete("/{id:guid}", Results<NoContent, NotFound> (Guid id, TodoStore store) =>
            store.Remove(id) ? TypedResults.NoContent() : TypedResults.NotFound());

        return routes;
    }

    private static Dictionary<string, string[]>? Validate(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return new() { ["title"] = ["Title is required."] };

        if (title.Trim().Length > MaxTitleLength)
            return new() { ["title"] = [$"Title must be {MaxTitleLength} characters or fewer."] };

        return null;
    }
}
