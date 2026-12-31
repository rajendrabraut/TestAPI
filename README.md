# TestAPI

A small ASP.NET Core (.NET 10) minimal API for trying patterns before they go into a real service: typed results, validation with problem details, health checks, OpenAPI and integration tests with `WebApplicationFactory`.

It keeps a to-do list in memory, so it runs with nothing else installed.

## Run

```bash
dotnet run --project src/TestApi        # http://localhost:5080
```

- `GET /health`
- `GET|POST /api/todos`, `GET|PUT|DELETE /api/todos/{id}`
- OpenAPI document at `/openapi/v1.json` in Development

`src/TestApi/TestApi.http` has ready-made requests for Visual Studio and VS Code.

## Test

```bash
dotnet test TestApi.slnx
```

## Layout

```
src/TestApi/              the API (Program.cs, Todos/ feature folder)
tests/TestApi.Tests/      integration tests over HTTP
```

Swap `TodoStore` for an EF Core or Dapper repository when you need real persistence; the endpoints only depend on its methods.
