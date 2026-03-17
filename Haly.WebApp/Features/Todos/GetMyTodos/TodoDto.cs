namespace Haly.WebApp.Features.Todos.GetMyTodos;

public record TodoDto(int Id, string Uri, string Name, string? ImageUrl, DateTimeOffset? CompletedAt);
