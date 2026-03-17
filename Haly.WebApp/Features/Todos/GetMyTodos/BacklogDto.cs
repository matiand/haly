namespace Haly.WebApp.Features.Todos.GetMyTodos;

public record BacklogDto
{
    public IEnumerable<TodoDto> All { get; init; }
    public IEnumerable<TodoDto> AlbumsAndPlaylists { get; init; }
    public IEnumerable<TodoDto> Tracks { get; init; }
}
