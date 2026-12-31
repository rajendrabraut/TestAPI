using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TestApi.Todos;

namespace TestApi.Tests;

public sealed class TodoEndpointsTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_returns_ok()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Created_todo_can_be_read_updated_and_deleted()
    {
        var create = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest("  Write tests  "));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);
        Assert.Equal("Write tests", created.Title);

        var update = await _client.PutAsJsonAsync($"/api/todos/{created.Id}", new UpdateTodoRequest("Write tests", true));
        var updated = await update.Content.ReadFromJsonAsync<Todo>();
        Assert.True(updated!.IsDone);

        var delete = await _client.DeleteAsync($"/api/todos/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        var gone = await _client.GetAsync($"/api/todos/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task Blank_title_is_rejected(string? title)
    {
        var response = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest(title));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_todo_returns_not_found()
    {
        var response = await _client.PutAsJsonAsync($"/api/todos/{Guid.NewGuid()}", new UpdateTodoRequest("x", false));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
